"""U002: the typed fragments that drift in the white past the end of Sunday's garden. Transparent PNGs, Special Elite (Apache 2.0, already in the project)."""
import os
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); OUT = os.path.join(ROOT, 'Assets', 'Art', 'Textures', 'Story')
FONT = ImageFont.truetype(os.path.join(ROOT, 'Assets', 'Resources', 'Fonts', 'SpecialElite.ttf'), 96)
LINES = ['beyond the hedge there was', '[describe the garden later]', 'and her father said', 'TK TK TK', 'the sky over the', 'Claire  Clare  Clara',
         'she was happy, and that was', '(what is past the garden?)', 'everyone came', 'and then']
os.makedirs(OUT, exist_ok=True)
for i, s in enumerate(LINES):
    w = int(FONT.getlength(s)) + 80; im = Image.new('RGBA', (w, 160), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.text((40, 20), s, font=FONT, fill=(30, 28, 26, 235))
    if i in (2, 5): d.line((40, 88, w - 40, 82), fill=(60, 30, 24, 230), width=7)   # struck through
    im = im.filter(ImageFilter.GaussianBlur(.6)); im.save(os.path.join(OUT, f'void_words_{i}.png'))
print('void words', len(LINES))
