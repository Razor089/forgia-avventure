#!/usr/bin/env python3
"""
Genera src/Forgia.Core/Catalogo/bestiario_srd.json dai dati SRD 5.2.1 (D&D 2024) di Open5e.

Fonte: https://github.com/open5e/open5e-api (cartella data/v2/wizards-of-the-coast/srd-2024),
contenuto del System Reference Document 5.2.1 di Wizards of the Coast, licenza CC-BY-4.0.

Uso: python3 scripts/bestiario_srd.py <cartella-con-Creature.json-CreatureAction.json-...>
I nomi italiani sono in scripts/nomi_mostri.txt (i draghi sono tradotti con una regola).
Il motore modella un attacco in mischia (con eventuali attacchi multipli) e uno a distanza:
capacità speciali, incantesimi e soffi non sono riprodotti, ma i danni aggiuntivi degli
attacchi vengono sommati al bonus ai danni per mantenere la pericolosità.
"""
import json, os, re, sys
from collections import defaultdict

cartella = sys.argv[1] if len(sys.argv) > 1 else '/tmp'
def carica(n):
    for nome in (n + '.json', 'o5_' + n + '.json'):
        p = os.path.join(cartella, nome)
        if os.path.exists(p): return json.load(open(p))
    raise FileNotFoundError(n)

creature = carica('Creature'); azioni = carica('CreatureAction'); attacchi = carica('CreatureActionAttack'); tratti = carica('CreatureTrait')
qui = os.path.dirname(os.path.abspath(__file__))

nomi = {}
for riga in open(os.path.join(qui, 'nomi_mostri.txt'), encoding='utf-8'):
    riga = riga.strip()
    if not riga or riga.startswith('#'): continue
    en, it, g = riga.split('|')
    nomi[en] = (it, g)

COLORI = {'Black': 'nero', 'Blue': 'blu', 'Green': 'verde', 'Red': 'rosso', 'White': 'bianco',
          'Brass': "d'ottone", 'Bronze': 'di bronzo', 'Copper': 'di rame', 'Gold': "d'oro", 'Silver': "d'argento"}
ETA = {'Young': 'giovane', 'Adult': 'adulto', 'Ancient': 'antico'}

def nome_italiano(en):
    if en in nomi: return nomi[en]
    m = re.match(r'(Young|Adult|Ancient) (\w+) Dragon$', en)
    if m: return (f"drago {COLORI[m.group(2)]} {ETA[m.group(1)]}", 'm')
    m = re.match(r'(\w+) Dragon Wyrmling$', en)
    if m: return (f"cucciolo di drago {COLORI[m.group(1)]}", 'm')
    raise KeyError('manca il nome italiano di ' + en)

TIPI = {'aberration': 'aberrazione', 'beast': 'bestia', 'celestial': 'celestiale', 'construct': 'costrutto', 'dragon': 'drago',
        'elemental': 'elementale', 'fey': 'folletto', 'fiend': 'immondo', 'giant': 'gigante', 'humanoid': 'umanoide',
        'monstrosity': 'mostruosità', 'ooze': 'melma', 'plant': 'vegetale', 'undead': 'non morto'}
TAGLIE = {'tiny': 'Minuscola', 'small': 'Piccola', 'medium': 'Media', 'large': 'Grande', 'huge': 'Enorme', 'gargantuan': 'Mastodontica'}
DANNI = {'slashing': 'Tagliente', 'piercing': 'Perforante', 'bludgeoning': 'Contundente', 'fire': 'Fuoco', 'cold': 'Freddo',
         'radiant': 'Radiante', 'necrotic': 'Necrotico', 'force': 'Forza', 'poison': 'Veleno', 'thunder': 'Tuono',
         'acid': 'Acido', 'lightning': 'Fulmine', 'psychic': 'Psichico'}
BIT = {k: 1 << i for i, k in enumerate(['', 'Tagliente', 'Perforante', 'Contundente', 'Fuoco', 'Freddo', 'Radiante', 'Necrotico',
                                         'Forza', 'Veleno', 'Tuono', 'Acido', 'Fulmine', 'Psichico']) if k}

ARMI = {
    'bite': 'un morso', 'claw': 'gli artigli', 'claws': 'gli artigli', 'slam': 'un colpo', 'tentacle': 'i tentacoli', 'tentacles': 'i tentacoli',
    'scimitar': 'la scimitarra', 'shortsword': 'la spada corta', 'longsword': 'la spada lunga', 'greatsword': 'lo spadone',
    'dagger': 'il pugnale', 'mace': 'la mazza', 'spear': 'la lancia', 'greatclub': 'il randello', 'club': 'la clava',
    'javelin': 'un giavellotto', 'shortbow': "l'arco corto", 'longbow': "l'arco lungo", 'light crossbow': 'la balestra leggera',
    'heavy crossbow': 'la balestra pesante', 'hand crossbow': 'la balestra a mano', 'sling': 'la fionda', 'gore': 'le corna',
    'horns': 'le corna', 'hooves': 'gli zoccoli', 'hoof': 'gli zoccoli', 'tail': 'la coda', 'sting': 'il pungiglione', 'beak': 'il becco',
    'talons': 'gli artigli', 'talon': 'gli artigli', 'fist': 'un pugno', 'unarmed strike': 'un colpo senz\'armi', 'rend': 'gli artigli',
    'tusk': 'le zanne', 'tusks': 'le zanne', 'pincer': 'la chela', 'pincers': 'le chele', 'touch': 'un tocco', 'greataxe': "l'ascia bipenne",
    'handaxe': "l'ascia", 'battleaxe': "l'ascia da battaglia", 'warhammer': 'il martello da guerra', 'maul': 'il maglio',
    'morningstar': 'la morning star', 'flail': 'il mazzafrusto', 'glaive': 'il falcione', 'halberd': "l'alabarda", 'pike': 'la picca',
    'rapier': 'lo stocco', 'trident': 'il tridente', 'whip': 'la frusta', 'quarterstaff': 'il bastone', 'sickle': 'il falcetto',
    'lance': 'la lancia da cavaliere', 'scythe': 'la falce', 'rock': 'un macigno', 'rocks': 'i macigni', 'boulder': 'un macigno',
    'longsword or warhammer': 'la spada lunga', 'ram': 'una carica', 'peck': 'il becco', 'constrict': 'le spire', 'stinger': 'il pungiglione',
    'pseudopod': 'uno pseudopodo', 'spit': 'uno sputo', 'radiant bolt': 'un dardo radioso', 'fire bolt': 'un dardo di fuoco',
    'arcane burst': 'un lampo arcano', 'eldritch blast': 'un lampo occulto', 'chain': 'le catene', 'chains': 'le catene',
    'whirlwind': 'il vortice', 'tongue': 'la lingua', 'proboscis': 'la proboscide', 'blood drain': 'un morso', 'antennae': 'le antenne',
    'wing': 'le ali', 'wings': 'le ali', 'flame': 'le fiamme', 'life drain': 'un tocco gelido', 'withering touch': 'un tocco avvizzente',
    'rotting touch': 'un tocco putrescente', 'chilling touch': 'un tocco gelido', 'burning touch': 'un tocco ardente',
}
GENERICI = {'Tagliente': 'un fendente', 'Perforante': 'un affondo', 'Contundente': 'un colpo'}

def nome_attacco(nome_azione, tipo_danno):
    n = re.sub(r'\s*\(.*?\)', '', nome_azione).strip().lower()
    n = re.sub(r'\s+attack$', '', n)
    if n in ARMI: return ARMI[n]
    for k in sorted(ARMI, key=len, reverse=True):
        if re.search(r'\b' + re.escape(k) + r'\b', n): return ARMI[k]
    return GENERICI.get(tipo_danno, 'un attacco')

def media(n, d):
    if not n or not d: return 0
    return n * (int(d.lstrip('Dd')) + 1) / 2

NUMERI = {'one': 1, 'two': 2, 'three': 3, 'four': 4, 'five': 5, 'six': 6}

def gs_testo(cr):
    v = float(cr)
    return {0.125: '1/8', 0.25: '1/4', 0.5: '1/2'}.get(v, str(int(v)))

def slug(s):
    return re.sub(r'[^a-z0-9]+', '_', s.lower()).strip('_')

azioni_di = defaultdict(list)
for a in azioni: azioni_di[a['fields']['parent']].append(a)
attacchi_di = defaultdict(list)
for k in attacchi: attacchi_di[k['fields']['parent']].append(k)
tratti_di = defaultdict(list)
for t in tratti: tratti_di[t['fields']['parent']].append(t['fields']['name'])

def mod(v): return (v - 10) // 2

risultato = []
for c in creature:
    f = c['fields']; pk = c['pk']
    it, genere = nome_italiano(f['name'])
    mischia, distanza, multi = [], [], 1
    for a in sorted(azioni_di[pk], key=lambda a: a['fields']['order_in_statblock'] or 0):
        af = a['fields']
        if af['action_type'] not in (None, 'ACTION'): continue
        if af['name'].lower().startswith('multiattack'):
            m = re.search(r'makes (one|two|three|four|five|six)\b', af['desc'] or '')
            if m: multi = NUMERI[m.group(1)]
            continue
        for k in attacchi_di[a['pk']]:
            kf = k['fields']
            dt = DANNI.get(kf['damage_type'] or '', 'Contundente')
            extra = media(kf['extra_damage_die_count'], kf['extra_damage_die_type']) + (kf['extra_damage_bonus'] or 0)
            voce = {
                'nome': nome_attacco(af['name'], dt), 'bonus': kf['to_hit_mod'] or 0,
                'n': kf['damage_die_count'] or 1, 'd': int((kf['damage_die_type'] or 'D4').lstrip('Dd')),
                'danni': (kf['damage_bonus'] or 0) + int(round(extra)), 'tipo': dt,
                'media': media(kf['damage_die_count'], kf['damage_die_type']) + (kf['damage_bonus'] or 0) + extra,
            }
            if not kf['damage_die_count'] and not kf['damage_bonus']: continue
            (distanza if kf['range'] else mischia).append(voce)
    mischia.sort(key=lambda v: -v['media']); distanza.sort(key=lambda v: -v['media'])
    m = mischia[0] if mischia else (distanza[0] if distanza else None)
    if m is None:
        fm = mod(f['ability_score_strength'])
        m = {'nome': 'un colpo', 'bonus': fm + 2, 'n': 1, 'd': 4, 'danni': max(fm, 0), 'tipo': 'Contundente'}
    r = distanza[0] if distanza else None

    tipo = TIPI.get(f['type'], f['type'])
    velocita = f['walk'] or f['fly'] or f['swim'] or f['climb'] or f['burrow'] or 0
    gst = gs_testo(f['challenge_rating'])
    voce = {
        'chiave': slug(f['name']), 'nome': it, 'nomeInglese': f['name'], 'genere': 'Femminile' if genere == 'f' else 'Maschile',
        'tipo': tipo, 'taglia': TAGLIE.get(f['size'], f['size']), 'gs': float(f['challenge_rating']), 'gsTesto': gst,
        'pf': f['hit_points'], 'ca': f['armor_class'], 'velocita': int(velocita),
        'percezione': f['passive_perception'] or 10, 'iniziativa': f['initiative_bonus'] if f['initiative_bonus'] is not None else mod(f['ability_score_dexterity']),
        'ts': [f['saving_throw_' + k] if f['saving_throw_' + k] is not None else mod(f['ability_score_' + k])
               for k in ['strength', 'dexterity', 'constitution', 'intelligence', 'wisdom', 'charisma']],
        'attacco': {k: m[k] for k in ['nome', 'bonus', 'n', 'd', 'danni', 'tipo']}, 'attacchi': max(1, min(multi, 4)),
        'distanza': {k: r[k] for k in ['nome', 'bonus', 'n', 'd', 'danni', 'tipo']} if r and r is not m else None,
        'resistenze': sum(BIT[DANNI[d]] for d in f['damage_resistances'] if d in DANNI),
        'vulnerabilita': sum(BIT[DANNI[d]] for d in f['damage_vulnerabilities'] if d in DANNI),
        'immunita': sum(BIT[DANNI[d]] for d in f['damage_immunities'] if d in DANNI),
        'nonMorto': f['type'] == 'undead', 'umanoide': f['type'] == 'humanoid',
        'fugaAgile': 'Nimble Escape' in tratti_di[pk], 'tempra': 'Undead Fortitude' in tratti_di[pk],
        'descrizione': f"{tipo[0].upper() + tipo[1:]} di taglia {TAGLIE.get(f['size'], f['size'])}, grado sfida {gst}.",
    }
    risultato.append(voce)

risultato.sort(key=lambda v: v['nome'])
dest = os.path.join(qui, '..', 'src', 'Forgia.Core', 'Catalogo', 'bestiario_srd.json')
with open(dest, 'w', encoding='utf-8') as out:
    json.dump({'fonte': 'System Reference Document 5.2.1 (CC-BY-4.0), dati strutturati da Open5e', 'mostri': risultato},
              out, ensure_ascii=False, indent=0)
print(len(risultato), 'mostri ->', os.path.normpath(dest))
