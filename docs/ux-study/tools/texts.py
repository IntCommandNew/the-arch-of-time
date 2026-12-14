# Writes the kit's text files (kit/texts/) from the app's own texts: Assets/_Project/Content/UiText.json and
# QuestContent.json. Run from anywhere: python docs/ux-study/tools/texts.py
# The hidden developer entry's texts (about.dev*) are left out: a visitor never sees them.
import json, os

here = os.path.dirname(os.path.abspath(__file__))
root = os.path.normpath(os.path.join(here, '..', '..', '..'))
content = os.path.join(root, 'Assets', '_Project', 'Content')
out = os.path.join(here, '..', 'kit', 'texts')
NAMES = {'en': 'English', 'ro': 'Romanian'}


def write(name, text):
    with open(os.path.join(out, name), 'w', encoding='utf-8', newline='\n') as f:
        f.write(text)


def cell(s):
    return s.replace('|', '\\|').replace('\n', '<br>')


# Interface texts
ui = [s for s in json.load(open(os.path.join(content, 'UiText.json'), encoding='utf-8'))['strings']
      if not s['key'].startswith('about.dev')]
intro = ('Keys group the texts by screen (e.g. `scan.*` = scanning, `guide.*` = the In Iasi guide). '
         '`{0}` marks a value filled in by the app.\n\n')
for lang in ('en', 'ro'):
    rows = ''.join('| `%s` | %s |\n' % (s['key'], cell(s[lang])) for s in ui)
    write('ui_%s.md' % lang, '# Every interface text (%s)\n\n%s| Key | Text |\n|---|---|\n%s'
          % (NAMES[lang], intro, rows))
rows = ''.join('| `%s` | %s | %s |\n' % (s['key'], cell(s['en']), cell(s['ro'])) for s in ui)
write('ui_texts.md', '# Every interface text, English and Romanian\n\n%s| Key | English | Romanian |\n|---|---|---|\n%s'
      % (intro, rows))

# The quest
q = json.load(open(os.path.join(content, 'QuestContent.json'), encoding='utf-8'))
for lang in ('en', 'ro'):
    t = lambda o: o[lang]
    g, ts, fin = q['greeting'], q['tutorialSeal'], q['finale']
    p = ['# The quest\'s texts (%s)\n' % NAMES[lang],
         'Everything the narrator (Mihail Sturdza) says and the cards show, in the order a player meets it. The '
         'narration is a recorded voice reading exactly these texts (a button on each card stops or replays it; a switch in Settings turns it off). In the quiz '
         'the answers appear in a random order; the right one is marked here **(right)**: a persona must choose as '
         'that person would, before looking at the mark.\n',
         '## Welcome (the first card at the academy)\n',
         '**%s** (%s)\n' % (t(g['title']), t(g['speaker'])),
         '*In Iași:* %s\n' % t(g['text']),
         '*Anywhere:* %s\n' % t(g['textFree']),
         '## The seals (second card)\n',
         '%s\n' % t(ts['intro']),
         'First seal, collected near the academy: **%s**\n' % t(ts['title']),
         '%s\n' % t(ts['text'])]
    for i, s in enumerate(q['stops']):
        p.append('## Stop %d: %s (%s)\n' % (i + 1, t(s['pieceName']), t(s['place'])))
        p.append('Chapter: %s\n' % t(s['chapter']))
        p.append('**Riddle:** %s\n' % t(s['riddle']))
        p.append('**Written clue** (Anywhere: shown above the map after the first wrong try): %s\n' % t(s['clue']))
        n = len(s['knowledge'])
        for k, page in enumerate(s['knowledge']):
            p.append('**Page %d of %d:** %s\n' % (k + 1, n, t(page)))
        for k, qq in enumerate(s['quiz']):
            p.append('**Question %d:** %s\n' % (k + 1, t(qq['question'])))
            p.append(''.join('- %s%s\n' % (t(a), ' **(right)**' if j == 0 else '')
                             for j, a in enumerate(qq['answers'])))
            p.append('*After answering:* %s\n' % t(qq['explanation']))
        p.append('**Secret (seal %d, only if every answer of this stop was right): %s**\n'
                 % (i + 2, t(s['secret']['title'])))
        p.append('%s\n' % t(s['secret']['text']))
    p.append('## The finale (at the academy, after all four pieces)\n')
    p.append('*In Iași:* %s\n' % t(fin['intro']))
    p.append('*Anywhere:* %s\n' % t(fin['introFree']))
    for st in fin['steps']:
        p.append('**%s:** %s\n' % (st['year'], t(st['text'])))
    p.append('**Legacy:** %s\n' % t(fin['legacy']))
    p.append('**%s** (only if all five seals were found): %s\n' % (t(fin['letter']['title']), t(fin['letter']['text'])))
    write('quest_%s.md' % lang, '\n'.join(p))
