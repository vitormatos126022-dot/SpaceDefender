from pathlib import Path
import argparse
import unicodedata
import hashlib
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Assets/SpaceDefender/Art/Definitiva'
SCALE = 1536 / 1050


def lookup(folder, prefix):
    def normalized(s):
        return ''.join(c for c in unicodedata.normalize('NFKD', s.casefold()) if c.isalnum())
    return next(p for p in folder.iterdir() if p.is_file() and normalized(p.stem).startswith(prefix))


def component(mask):
    labels, count = nd.label(mask)
    if not count:
        raise ValueError('Recorte sem pixels de primeiro plano.')
    bins = np.bincount(labels.ravel())
    bins[0] = 0
    return labels == bins.argmax()


def crop(image, rect):
    return image.crop(tuple(round(n * SCALE) for n in rect))


def isolate(im, method):
    rgba = np.asarray(im).copy()
    rgb = rgba[..., :3].astype(float)
    r, g, b = rgb.transpose(2, 0, 1)
    source_alpha = rgba[..., 3].astype(float)
    if method == 'hero' or method == 'climb':
        sure = source_alpha >= 100
        if method == 'climb':
            rails = (r > b * 1.32 + 10) & (g > b * 1.15 + 7) & (r > 75)
            sure &= ~rails
        keep = component(nd.binary_closing(sure, iterations=1) | sure)
        keep = nd.binary_fill_holes(keep)
        fringe = nd.binary_dilation(keep, iterations=2)
        keep_alpha = np.where(keep, np.minimum(255, source_alpha * 1.20), np.where(fringe, source_alpha * .64, 0))
        if method == 'climb':
            keep_alpha[rails & ~keep] = 0
    else:
        # O cartão escuro tem pouca luminância. A máscara é estimada a partir
        # do metal, das áreas luminosas e dos contornos conectados do objeto.
        border = np.concatenate((rgb[0], rgb[-1], rgb[:, 0], rgb[:, -1]))
        background = np.median(border, axis=0)
        distance = np.sqrt(((rgb - background) ** 2).sum(axis=-1))
        proposal = ((distance > 53) & (np.max(rgb,axis=2) > 69)) | ((r > g * 1.24 + 18) & (r > 78))
        cyan_board = (r < 24) & (g > 1.36 * r + 28) & (b > g + 9) & (b < 119)
        proposal &= ~cyan_board
        proposal &= source_alpha > 66
        keep = component(nd.binary_closing(proposal, iterations=2) | proposal)
        keep = nd.binary_fill_holes(keep)
        near = nd.binary_dilation(keep)
        keep_alpha = np.where(keep, np.where(source_alpha > 135, 255, source_alpha), np.where(near & (distance > 37), 105, 0))
    rgba[..., 3] = keep_alpha.clip(0, 255).astype(np.uint8)
    rgba[rgba[..., 3] < 9] = 0
    cut = Image.fromarray(rgba)
    return cut.crop(cut.getbbox())


def canvas(image, size, feet, max_height, max_width, scale=None):
    z = scale if scale is not None else min(max_height / image.height, max_width / image.width)
    z = min(z, max_width / image.width, max_height / image.height)
    image = image.resize((round(image.width * z), round(image.height * z)), Image.Resampling.LANCZOS)
    output = Image.new('RGBA', size)
    output.alpha_composite(image, ((size[0]-image.width)//2, feet-image.height))
    return output


# Contornos em coordenadas da tela final. As faixas entre os membros pertencem
# aos degraus da folha e n?o ao personagem.
CLIMB_OUTLINES = [
    [(94, 96),(95, 90),(100, 83),(98, 75),(103, 68),(115, 61),(132, 60),(142, 64),(149, 74),(145, 88),
     (149, 90),(150, 82),(151, 64),(154, 59),(160, 58),(162, 63),(161, 86),(165, 91),(156, 107),(147, 115),
     (142, 126),(149, 125),(156, 129),(158, 137),(154, 148),(147, 152),(153, 158),(150, 163),(132, 163),
     (130, 153),(136, 145),(126, 149),(126, 166),(124, 181),(129, 192),(125, 197),(109, 195),(104, 191),
     (108, 183),(106, 176),(106, 155),(103, 147),(105, 137),(104, 126),(95, 125),(92, 121),(92, 108)],
    [(93, 109),(94, 101),(104, 94),(100, 87),(101, 75),(111, 67),(125, 64),(136, 67),(143, 72),(148, 89),
     (151, 86),(148, 80),(147, 67),(151, 60),(165, 61),(169, 66),(165, 90),(160, 102),(148, 113),(144, 127),
     (154, 126),(161, 134),(162, 143),(156, 158),(151, 162),(156, 168),(141, 169),(131, 166),(131, 158),
     (136, 149),(124, 150),(124, 167),(123, 182),(126, 192),(122, 199),(104, 199),(100, 194),(104, 187),
     (102, 173),(104, 152),(102, 142),(103, 130),(94, 127),(92, 120)],
    [(89, 117),(91, 105),(97, 98),(100, 96),(94, 88),(94, 80),(101, 71),(113, 66),(128, 67),(138, 72),
     (143, 82),(142, 94),(147, 91),(144, 81),(146, 71),(151, 66),(159, 66),(161, 72),(160, 94),(158, 106),
     (150, 113),(143, 120),(141, 128),(151, 128),(158, 133),(160, 141),(156, 153),(151, 158),(153, 167),
     (145, 170),(133, 171),(131, 162),(133, 154),(126, 150),(120, 155),(122, 174),(120, 186),(123, 196),
     (119, 202),(102, 202),(98, 197),(101, 185),(99, 175),(101, 155),(99, 146),(100, 134),(94, 129),(90, 126)],
    [(94, 102),(100, 96),(101, 93),(98, 87),(99, 77),(108, 67),(118, 61),(132, 60),(144, 66),(150, 76),
     (151, 87),(155, 87),(154, 78),(151, 73),(152, 63),(162, 59),(168, 62),(169, 70),(165, 88),(166, 96),
     (159, 108),(149, 117),(149, 126),(157, 128),(161, 136),(160, 147),(155, 153),(156, 159),(153, 167),
     (139, 169),(131, 164),(133, 155),(137, 146),(126, 149),(125, 164),(125, 182),(129, 193),(125, 198),
     (106, 200),(102, 195),(107, 184),(103, 176),(103, 159),(105, 146),(103, 138),(103, 127),(94, 125),(92, 119)]
]


def trim_climb(frame, number):
    # Rasteriza o recorte em resolu??o superior para suavizar os limites.
    mask = Image.new('L', (frame.width * 3, frame.height * 3))
    ImageDraw.Draw(mask).polygon([(x * 3, y * 3) for x, y in CLIMB_OUTLINES[number - 1]], fill=255)
    cut = np.asarray(frame).copy()
    alpha = np.asarray(mask.resize(frame.size, Image.Resampling.LANCZOS)).astype(np.uint16)
    cut[..., 3] = cut[..., 3].astype(np.uint16) * alpha // 255
    cut[cut[..., 3] < 9] = 0
    return Image.fromarray(cut)


def extract(folder):
    hero_file = lookup(folder, 'folhadespritesdoastronautascifi')
    robot_file = lookup(folder, 'spritesheetderobossci')
    hero = Image.open(hero_file).convert('RGBA')
    robots = Image.open(robot_file).convert('RGBA')
    (OUT/'Astronauta').mkdir(parents=True,exist_ok=True)
    (OUT/'Robos').mkdir(exist_ok=True)
    (OUT/'Objetos').mkdir(exist_ok=True)
    for name, rect in [('Heroi',(6,17,208,443))]:
        isolate(crop(hero,rect),'hero').save(OUT/'Astronauta'/f'{name}.png')
    groups = {
        'Parado': ([(246,305),(345,408),(447,510)],(35,130)),
        'Andar': ([(257,339),(386,469),(517,597),(644,725),(779,858),(912,1005)],(171,254)),
        'Correr': ([(245,337),(369,464),(508,606),(638,740),(771,874),(911,1010)],(295,377)),
        'Pulo': ([(554,628),(630,709),(713,787),(792,861),(871,946),(962,1033)],(32,130)),
        'Escalar': ([(247,277),(309,346),(373,404),(430,463)],(428,516))
    }
    idle_scale = 153 / isolate(crop(hero,(246,35,305,130)),'hero').height
    for name,(xs,ys) in groups.items():
        for i,(a,b) in enumerate(xs,1):
            method='climb' if name=='Escalar' else 'hero'
            cut= isolate(crop(hero,(a,ys[0],b,ys[1])), method)
            feet = 203 if name not in ('Pulo','Escalar') else ((203,197,185,184,195,203)[i-1] if name=='Pulo' else 202 + ((i-1)%3)*3)
            scale = idle_scale if name!='Escalar' else 145 / cut.height
            frame=canvas(cut,(256,256),feet,164,170,scale)
            if name=='Escalar': frame=trim_climb(frame,i)
            frame.save(OUT/'Astronauta'/f'{name}{i:02}.png')

    for name, xs, ys in (
        ('Patrulha',[(451,500),(501,551),(551,601),(601,650),(650,701),(701,750)],(33,94)),
        ('Aranha',[(451,503),(504,555),(555,605),(605,656),(656,707),(707,755)],(253,301)),
    ):
        for i,(a,b) in enumerate(xs,1):
            cut=isolate(crop(robots,(a,ys[0],b,ys[1])),'matte')
            canvas(cut,(256,256),190,118 if name=='Patrulha' else 82,122).save(OUT/'Robos'/f'{name}{i:02}.png')

    objects = {
        'Plataforma': ((10,464,159,498),None),
        'PlataformaVerde': ((165,464,305,498),None),
        'PlataformaReator': ((316,464,433,498),None),
        'Escada': ((459,461,507,565),None),
        'Celula': ((824,467,862,531),((96,112),93,74,48)),
        'PortaFechada': ((915,461,1029,564),((192,256),251,244,154)),
        'Espinhos': ((11,639,103,679),((192,96),87,48,171)),
    }
    for name,(rect,layout) in objects.items():
        cut=isolate(crop(robots,rect),'matte')
        if name=='PortaFechada':
            arch=Image.new('RGBA',(192,256))
            arch.alpha_composite(cut.resize((153,244),Image.Resampling.LANCZOS),(19,7))
            cut=arch
        elif layout:
            cut=canvas(cut,*layout)
        cut.save(OUT/'Objetos'/f'{name}.png')

    # A saída aberta reaproveita a moldura recortada e revela um vão iluminado.
    door = Image.open(OUT/'Objetos/PortaFechada.png').convert('RGBA')
    draw = ImageDraw.Draw(door)
    opening=[(58,68),(68,57),(124,57),(134,68),(134,244),(58,244)]
    draw.polygon(opening,fill=(12,25,38,255))
    for k in range(30):
        draw.line((61,75 + k*5,131,75 + k*5),fill=(17,35+k//3,50+k//2,255),width=3)
    draw.rounded_rectangle((66,76,70,230),radius=2,fill=(86,247,207,255))
    draw.rounded_rectangle((122,76,126,230),radius=2,fill=(86,247,207,255))
    draw.polygon([(96,119),(109,140),(101,140),(101,156),(91,156),(91,140),(83,140)],fill=(141,255,220,255))
    draw.line((60,240,132,240),fill=(100,239,203,255),width=5)
    door.save(OUT/'Objetos/PortaAberta.png')
    for file in (hero_file,robot_file):
        print(hashlib.sha256(file.read_bytes()).hexdigest(),ascii(file.name))


if __name__ == '__main__':
    ap=argparse.ArgumentParser(description='Extrai quadros e adereços das duas folhas fornecidas.')
    ap.add_argument('originais',type=Path)
    extract(ap.parse_args().originais)
