# 이미지 생성 기록

생성일: 2026-11-13 (KST). 사용 도구: built-in `image_gen.imagegen`. 사용자 첨부 화면은 스타일 참조로 사용했습니다. 생성 결과는 자르거나 다시 저장하지 않고 원본 PNG를 복사했으며, 앱이 균등 셀을 선택해서 렌더링합니다.

## characters

Transparent background: true

Use case: stylized-concept. Asset type: transparent game sprite atlas for a Windows desktop toy. The attached reference is STYLE REFERENCE ONLY: use the lovely polished Korean/Japanese chibi anime characters seated at small warm wooden desks in its upper panel. Create a NEW sprite atlas, not a screenshot or UI. Transparent background. EXACT strict regular grid of 4 columns by 3 rows, 1536x1152 pixels, each cell 384x384, no grid lines. Each cell contains one entire small wooden desk, laptop, chair, and large-headed adorable anime office character; never crop any part. Cell content centered horizontally, desk feet aligned at 88% cell height, leave 8% transparent gutters all around. Four consistent character identities left to right: (1) warm dark-brown long-haired woman in cream cardigan; (2) silver-bob-haired girl with teal cat-ear headphones, pale blue hoodie; (3) tousled deep-purple-haired boy with blue jacket; (4) lilac-haired round-glasses girl with yellow star hairclip and purple cardigan. Same identities, sizes, clothing, desks and placement in each row. ROW 1: all typing on laptops with both hands down, focused gentle expressions. ROW 2: all raising ONE hand cheerfully beside their heads, smiling, laptop and desk remain exactly aligned. ROW 3: all resting with relaxed eyes, hands down by laptop, gentle sleepy contented expressions. High-quality soft detailed painted anime rendering like reference, big sparkling eyes, cute two-head proportions, delicate linework, warm wooden desks. Characters fully opaque. No ground, no background scene, no labels, no text, no logos, no symbols, no speech bubbles, no checkmarks, no watermark. Exactly 12 complete desk-character sprites. Layout is a production sprite grid so strict equal cell placement matters.

## forest

Transparent background: false

Use case: stylized-concept. Asset type: wide backdrop for a tiny desktop companion widget. Create ONLY an empty softly painted dreamy blue forest backdrop inspired by the blue forest in the upper panel of the reference screenshot. Landscape 1536x768. Deep teal and azure tree trunks softly blurred in the distance, luminous cyan shafts of light from upper left, rounded lush blue foliage at left and right, peaceful magical evening atmosphere, rich painterly anime game background, very gentle contrast in the center so foreground characters and cream speech bubbles will read well. Dark navy lower edge, a quiet subtly indicated horizontal ground plane at bottom. NO characters, desks, furniture, writing, interface, logos, frames, watermark or speech bubbles. The user particularly loves the cool luminous blue woodland mood in the reference.

## characters 추가 8명 (0.3, 2026-12-14 KST)

Codex의 built-in 이미지 생성으로 4명씩 두 장을 만들었다. 위 characters 시트와 앱 화면을 기준 그림으로 붙였고, 시트마다 후보 2장 가운데 칸 경계를 넘지 않은 두 번째 후보를 골랐다. `tools/compose_atlas.py`가 책상 다리 바깥 폭 · 가운데 · 다리 선을 기존 시트에 맞춰(캐릭터마다 배율 하나, 칸마다 위치) 12열 × 3행 `assets/characters.png`로 합쳤다(배율 0.967 ~ 0.993, 잘린 칸 0). 기존 4명 원본은 `assets/characters_base4.png`.

### 시트 A (주황 포니테일 · 금발 안경 · 남흑색 양갈래 · 하늘색 머리)

Cute SD characters using laptops at desks, for a desktop widget. Transparent background.
Use case: stylized-concept. Asset type: transparent PNG sprite atlas for a Windows desktop toy widget.

Use the attached 4-by-3 sheet as the exact STYLE AND LAYOUT REFERENCE. Replace the characters in all twelve positions with the FOUR NEW identities below. Keep the reference's polished Korean/Japanese chibi anime rendering, sparkling large eyes, two-head proportions, delicate linework, fine hair highlights, soft painted shading and blush. Match the reference's camera angle and scale, with each character seated behind the laptop. Keep the same small warm wooden desk with rounded edges and two short visible legs, open dark grey laptop on the viewer's left, and brown chair behind the character. Repeat this furniture at exactly the same size and position within every cell.

One landscape canvas with a 4:3 aspect ratio. EXACTLY FOUR columns across and THREE rows down, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Center the desk horizontally, with left and right edges at about 10% and 90% of the cell width, tabletop at 80% of cell height and desk feet at 96%. Top of hair about 4% down from each cell's top. Preserve transparent space between sprites and around all four outer edges, including below the bottom row's desk feet. No touching, overlapping or cropping at any cell boundary. The sheet is sliced by a program.

Keep the same four identities in this left-to-right order in ALL THREE rows, with identical faces, hairstyles, accessories, clothing and scale down each column.
Column 1: girl with bright orange hair in a high ponytail, a green star hairclip, light freckles and a mint-green zip hoodie.
Column 2: boy with fluffy blond hair, round amber-tinted glasses and a beige knit vest over a white collared shirt.
Column 3: girl with long navy-black twin tails tied with white ribbons and a white blouse with a navy sailor collar.
Column 4: boy with messy sky-blue hair, a small adhesive bandage on his cheek and a navy-and-orange varsity jacket.

TOP ROW, working: all four have open eyes, focused gentle expressions, both hands down typing on their laptops.
MIDDLE ROW, finished: all four smile broadly and wave ONE hand high beside their head on the viewer's right, with the open palm and spread fingers clearly visible. Four distinct raised palms, one per character. Each other hand stays down by the keyboard. Keep all laptops and desks aligned exactly as above.
BOTTOM ROW, resting: all four have their eyes gently closed with sleepy, contented smiles and both hands down resting by the laptop.

Fully opaque characters and furniture on true transparent alpha. Exactly 12 complete desk-character sprites. No characters from the old sheet. No grid lines, floor, background scene, shadow plates, text, labels, logos, floating symbols, speech bubbles, checkmarks or watermark.

### 시트 B (분홍 토끼귀 · 검은 삐죽머리 · 에메랄드 땋은 머리 · 곰귀 비니)

Transparent background. Use case: stylized-concept. Asset type: transparent game sprite atlas for a Windows desktop toy widget. The attached four-column sheet is the STYLE AND LAYOUT REFERENCE. Replace the characters in all 12 cells with the FOUR NEW characters described below. Preserve the reference's polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework, soft painted shading, and exact desk, dark laptop and brown chair design, size and placement. The new cast should look like part of the same set. Do not reuse the original characters.

One landscape 4:3 transparent PNG. EXACT strict regular grid of 4 columns by 3 rows, every cell the same square size, no visible grid lines. Each cell contains one entire small warm wooden desk with both short legs fully visible, a dark grey laptop on the viewer's left, a brown chair and one large-headed adorable anime office character. Match the reference camera angle. In every cell the desk feet end at 96% of cell height, content is between 10% and 90% of cell width, and the top of the head including any ears is at about 4% of cell height. Keep clear transparent gutters on all sides, including above the ears and below every desk. Never crop any part, overlap cells or join adjacent desks. Repeat the same furniture at the same relative position in every cell. Strict equal placement matters because the sheet is sliced by a program.

Four consistent identities from left to right, repeated in the same order for all three rows:
Column 1: girl with pastel-pink short wavy hair, a white bunny-ear headband, and a pastel pink cardigan over a white tee.
Column 2: boy with spiky black hair, red headphones around his neck, and a black-and-red track jacket.
Column 3: girl with a long emerald-green side braid draped over one shoulder, a small leaf hairpin, and an oversized mustard-yellow hoodie.
Column 4: girl with a chestnut-brown curly bob wearing a brown bear-ear knit beanie and a cozy brown knit sweater.
Keep each character's face, hair, accessories, clothing and scale identical down their column. Change only the pose and expression as in the attached sheet.

ROW 1, top: all four typing on laptops with both hands on the keyboard, focused gentle expressions, eyes open.
ROW 2, middle: all FOUR waving ONE hand cheerfully beside their heads on the viewer's right, open palm facing the viewer with fingers clearly visible, bright wide smiles. Each waving hand must be easy to see beside the face. Keep the other hand down at the keyboard. Laptop and desk exactly aligned with row 1.
ROW 3, bottom: all four resting with eyes gently closed, both hands down by the laptop, sleepy contented expressions.

Exactly 12 complete desk-character sprites. Characters and furniture fully opaque, everything around them true transparent alpha. No ground, background scene, shadow plate, labels, text, logos, symbols, speech bubbles, checkmarks or watermark.

## 권한 요청 자세 (0.3.2, 2026-12-14 KST)

Codex의 built-in 이미지 생성으로 4명씩 세 장을 만들었다. 지금 앱의 시트에서 그 4명의 4 × 3 칸(작업 · 손 들기 · 휴식)을 잘라 기준 그림으로 붙였고, 1행은 책상 위치를 재는 기준으로 다시 그리게 한 뒤 2 · 3행만 쓴다(2행 = 서류를 가슴 앞에, 3행 = 서류를 얼굴 옆으로 높이). 시트마다 후보 2장 가운데 1 ~ 4번은 후보 2(후보 1은 2행 머리가 위 칸으로 2 ~ 3 px 넘음), 5 ~ 8번 · 9 ~ 12번은 후보 1을 골랐다. `tools/add_rows.py`가 캐릭터마다 기존 세 칸의 책상 폭 · 가운데 · 다리 선에 맞춰 `assets/characters.png`의 4 · 5행으로 붙였다(배율 0.977 ~ 0.997). 아래는 고른 후보에 실제로 쓴 프롬프트 전문이다.

### 1 ~ 4번 (진갈색 긴 머리 · 은발 고양이귀 · 진보라 머리 · 연보라 안경)

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute chibi characters using laptops at desks for a Windows desktop toy widget. Edit the attached 4-by-3 sprite sheet. Preserve the entire first row and the furniture throughout. Replace the waving and sleeping poses in the two lower rows with two consecutive frames of a character presenting a document to the viewer with BOTH hands. Keep all FOUR original characters: match each character's face, hair, accessories, clothing, colors and scale exactly, and keep the polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework and soft painted shading of the attached artwork.

One landscape 4:3 canvas like the reference. EXACTLY FOUR columns and THREE rows, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Keep the exact small warm wooden desk with both short legs fully visible, dark grey open laptop on the viewer's left and brown chair, same size and placement in every cell. Desk feet at 96% of each cell's height, content between 10% and 90% of cell width, top of the head including ears at about 4% of cell height. Leave transparent clearance around each sprite, including the bottom row's desk feet and every raised hand and paper. Never crop, overlap or join cells. A program will slice the sheet at exact quarters horizontally and thirds vertically.

Columns, left to right, same order in EACH of the three rows as the attached sheet: (1) woman with warm dark-brown long wavy hair in a cream knit cardigan; (2) silver-bob-haired girl with teal-trimmed black cat-ear headphones and a pale blue hoodie; (3) boy with tousled deep-purple hair, headphones around his neck and a blue jacket; (4) lilac-haired girl with round glasses, dark bow, yellow star hairclip and a purple cardigan. Keep the same person in each column.

ROW 1, top, all four: same as the attached sheet's top row, typing on the laptop with both hands, focused gentle expression. No paper here.
ROW 2, middle, all four, asking permission: each character turns toward the viewer with hopeful, slightly pleading eyes, raised eyebrows and a small shy smile, holding up ONE small white sheet of paper directly in front of the chest with BOTH hands, showing it to the viewer like asking a boss to approve a document. Keep its upper edge just below the chin, clear of the face. Show one hand gripping each side of the paper, both grips clearly visible, clear of the laptop. The paper faces the viewer, plain white with only a few faint straight grey horizontal lines and no readable text.
ROW 3, bottom, all four, asking permission with paper raised: the same characters lift the SAME paper visibly HIGHER, beside the cheek on the viewer's right, with BOTH hands still visibly gripping its two opposite edges. The top of the paper now reaches eye level beside the face. Lean slightly forward, eyes wide and eager, mouth a little open in an excited smile as if asking the viewer to please check this. Keep both eyes and the smile visible. Same paper size, shape, faint lines and orientation as row 2. Keep hands and paper inside the cell. Each desk, laptop and chair stays fixed.

The two lower rows should read clearly when alternated at 214 by 214 pixels per cell: eight papers total, one per person in each lower row, two hands holding each paper. Fully opaque characters, white paper and furniture on true transparent alpha. Exactly 12 complete desk-character sprites. No lettering, numbers, handwriting, stamps, labels, logos, symbols, exclamation or question marks, speech bubbles, checkmarks, ground, background scene, shadow plates or watermark. No one-handed wave, no sleeping, no extra hands.

### 5 ~ 8번 (주황 포니테일 · 금발 안경 · 남흑색 양갈래 · 하늘색 머리)

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute SD chibi characters seated at desks using laptops for a Windows desktop toy widget. Edit the attached 4-by-3 sprite sheet. Preserve its exact layout and the SAME FOUR characters. Keep row 1 as the alignment reference. Replace the old poses in rows 2 and 3 with two frames of a two-handed document presentation. These eight sprites each hold one white sheet of paper.

One landscape 4:3 canvas matching the reference (1448 by 1086, 362 by 362 per cell). EXACTLY FOUR columns and THREE rows, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Keep the exact small warm wooden desk with both feet, open dark grey laptop on the viewer's left and brown chair, same size and placement in every cell in all three rows. Desk feet at 96% of cell height, content between 10% and 90% of cell width, top of the head at about 4% of cell height. Leave clear transparent space around every sprite including between the feet and the next row's hair, and below the last row of desks. Every hand and paper stays inside its own square. Never crop, overlap or join cells. The sheet is sliced by a program.

Keep each character's face, hair, accessories, clothing, colors and scale exactly as pictured. Match the polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework and soft painted shading of the reference. Repeat these four in the same order from left to right in EVERY row:
1. Girl with a bright orange high ponytail, green star hairclip, light freckles and mint-green zip hoodie.
2. Boy with fluffy blond hair, round amber-tinted glasses and beige knit vest over a white collared shirt.
3. Girl with long navy-black twin tails tied with white ribbons and a white blouse with a navy sailor collar.
4. Boy with messy sky-blue hair, a small adhesive bandage on his cheek and navy-and-orange varsity jacket.

ROW 1, top four: identical to the reference top row, typing on the laptop with both hands, focused gentle expression. No paper in this row.

ROW 2, middle four, asking permission: each character turns toward the viewer with hopeful, slightly pleading eyes, gently raised eyebrows and a small shy smile. Hold ONE small white sheet of paper with BOTH hands directly in front of the chest, just below the chin, showing it to the viewer like asking a boss to approve a document. Both little hands are clearly visible gripping opposite edges of the same sheet, one hand on each side. Paper faces the viewer, plain opaque white with just a few faint straight light grey horizontal lines. Keep the paper and hands clear of the laptop. Desk and laptop unchanged.

ROW 3, bottom four, asking permission with the document raised HIGHER: each character lifts the SAME paper with BOTH hands up BESIDE the face on the viewer's right, next to the cheek with the paper's top edge up near eye level. Show two distinct hands still gripping opposite edges of the paper. Lean slightly forward, eyes wide and eager, mouth a little open as if asking the viewer to check the document. Keep the face visible. Match the paper size, color and lines of row 2. Make the upward change from chest to beside the face obvious even at 214 by 214 per sprite. Paper and hands stay within the square. Furniture stays fixed.

Fully opaque characters, paper and furniture on true transparent alpha. Exactly 12 complete desk-character sprites, eight clearly visible papers total. No writing, letters, numbers or stamps on the paper, no labels, logos, symbols, exclamation or question marks, speech bubbles, checkmarks, ground, background scene, shadow plates or watermark. No one-handed wave, no extra hands, no sleeping pose.

### 9 ~ 12번 (분홍 토끼귀 · 검은 삐죽머리 · 에메랄드 땋은 머리 · 곰귀 비니)

Transparent background. Use case: stylized-concept. Asset type: transparent sprite atlas of cute super-deformed chibi characters using laptops at their desks for a Windows desktop toy widget. Edit the supplied reference sprite sheet. Preserve its exact layout, its entire top row, and all twelve sets of furniture. Replace the poses in the lower two rows with the two stages of a two-handed document presentation described below. The result is one finished sprite sheet.

One landscape 4:3 canvas, EXACTLY FOUR columns and THREE rows, twelve equal square cells with no visible grid. Each cell contains one entire isolated character seated in a brown chair at a small warm wooden desk, with an open dark grey laptop on the viewer's left. Match the reference designs, scale, outlines and placement of the desk, laptop and chair precisely in every cell. Each desk spans roughly 10% to 90% of the cell width. Both feet of each desk end at 96% of its cell height. The top of the head including ears or hat is about 4% from the top of each cell. Leave a clear transparent gap on all four sides of each sprite, including below the feet of the bottom row and around hands and paper. Never crop, overlap or join cells. The sheet is sliced by a program.

Keep the SAME FOUR characters from the attached sheet in their exact column order. Match each face, eye color, hairstyle, accessories, outfit, colors and scale. Preserve the polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework, soft painted shading and finely rendered hair and fabric of the reference. Each column shows the same individual three times.
Column 1: girl with pastel-pink short wavy hair, pink-violet eyes, a white bunny-ear headband and a pastel pink cardigan over a white tee.
Column 2: boy with spiky black hair, ruby eyes, red headphones around his neck and a black-and-red track jacket with white sleeve stripes.
Column 3: girl with a long emerald-green side braid, green eyes, a small leaf hairpin and an oversized mustard-yellow hoodie.
Column 4: girl with a chestnut-brown curly bob, warm brown eyes, a brown bear-ear knit beanie and a cozy brown knit sweater.

ROW 1, TOP, four typing sprites. Keep the reference top row: each character typing on the laptop with both hands, focused gentle expression, no paper.

ROW 2, MIDDLE, four asking-permission sprites. Each character turns toward the viewer with hopeful, slightly pleading eyes, gently raised eyebrows and a small shy closed-mouth smile. Each shows ONE small white sheet of paper to the viewer at CHEST height, directly below the chin, as if asking for approval. BOTH hands are clearly visible gripping opposite edges of the same paper, one hand on each side. The paper faces the viewer and is easy to see beside the laptop. It is plain opaque white with just a few faint, straight light-grey horizontal rules and no readable text. The desk and laptop remain in place.

ROW 3, BOTTOM, four raised-paper sprites. Repeat the middle row with the SAME piece of paper at the SAME size now lifted distinctly HIGHER, beside the cheek on the viewer's right, its top edge at eye level. BOTH hands visibly grip the sheet, one on each edge, with both arms lifted together. Keep the face visible. Each character leans slightly forward with wide eager eyes and a slightly open smiling mouth. Keep the paper and hands entirely inside the cell. Keep the same furniture, character scale and framing as in the middle row. These two rows should animate the paper moving from chest height to beside the face.

Exactly twelve complete desk-character sprites, with eight sheets of paper in total, one in every middle and bottom cell. Fully opaque characters, furniture and paper on true transparent alpha. No writing, letters, numbers, stamps, labels, logos, symbols, speech bubbles, checkmarks, exclamation marks, question marks, watermarks, floor, background scene or shadow plates. No one-handed wave.

## 이야기 자세 (0.3.6, 2026-12-21 KST)

동료 의견(「세션 간 작업이 오고 가는 걸 보고 싶다 · 둘이 사이좋게 얘기 나누면 좋겠다」)으로, 세션끼리 메시지를 주고받거나 Claude 세션이 Codex에 하청을 줄 때 쓰는 자세 두 줄을 더했다. Codex의 built-in 이미지 생성으로 4명씩 세 장을 만들었다. 지금 앱의 시트에서 그 4명의 4 × 3 칸(작업 · 손 들기 · 휴식)을 잘라 기준 그림으로 붙였고, 1행은 책상 위치를 재는 기준으로 다시 그리게 한 뒤 2 · 3행만 쓴다(2행 = 왼쪽 동료를 보며 이야기, 3행 = 오른쪽 동료를 보며 이야기, 노트북은 두 줄 모두 보는 사람의 왼쪽). 세 장 모두 후보 1을 골랐다(1 ~ 4번 후보 2는 2행 머리가 위 칸 경계를 1 px 넘음, 5 ~ 8번 후보 2는 3행 4열 반창고가 빠짐). `tools/add_rows.py --keep 5`가 캐릭터마다 기존 세 칸의 책상에 맞춰 `assets/characters.png`의 6 · 7행으로 붙였다(배율 0.981 ~ 0.994, 잘린 칸 0). 「…」 말풍선과 주황 점선은 그림이 아니라 앱이 그린다. 아래는 고른 후보에 실제로 쓴 프롬프트 전문이다.

### 1 ~ 4번 (진갈색 긴 머리 · 은발 고양이귀 · 진보라 머리 · 연보라 안경)

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute chibi characters seated at desks with laptops for a Windows desktop toy widget. Make one landscape 4:3 PNG. Use the attached 4-by-3 sheet as a precise layout and identity reference. KEEP the top row as the typing alignment reference. REPLACE the actions of the middle and bottom rows with two opposite directions of friendly conversation. The reference waving and sleeping poses must be gone.

EXACTLY FOUR columns and THREE rows, twelve equal square cells with invisible boundaries. A program slices the canvas at 25%, 50% and 75% of its width and at one third and two thirds of its height. Center one complete separate sprite in each square. Keep the original scale and registration in every cell: content spans approximately 10% to 90% of the cell width, top of hair or cat ears at 2-6% of the cell height, bottoms of both wooden desk feet at 96%. Leave clear transparent air all around each sprite, even at the outer edges. No clipping, touching, overlap or joining between cells. The same small warm wooden desk with rounded edges and two short legs is straight-on, the same dark grey open laptop is ALWAYS on the viewer's LEFT side of the desk, and the same brown chair is behind the sitter. Keep this furniture identical in size, design, position and orientation in all twelve cells. Only the person turns. Never flip the whole sprite.

The SAME FOUR characters repeat in the SAME ORDER across all three rows. Closely match each original face, hair silhouette, accessories, clothing, colors and scale, the polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework and soft painted shading. Column 1: woman with long wavy warm dark-brown hair and a cream knit cardigan. Column 2: silver-bob-haired girl wearing black headphones with glowing teal cat-ear trim and a pale blue hoodie. Column 3: boy with tousled deep-purple hair, headphones around his neck and a blue jacket. Column 4: lilac-haired girl with round glasses, a yellow star hairclip, dark bow and a purple cardigan. Preserve the distinctive details of the reference in each view.

ROW 1, TOP, all four TYPING: redraw the reference top row, both hands on the keyboard, focused gentle expressions, looking at the laptop.

ROW 2, MIDDLE, all four CHATTING TO SCREEN LEFT: each seated person turns head and upper torso into a clear three-quarter view toward the LEFT edge of the image. In every cell the nose points left and both pupils look horizontally to the LEFT, past the laptop at an unseen friend at eye level. Bright cheerful open-mouth smile, mid-sentence. On the LEFT side of each sprite, just above the laptop, show one hand at shoulder height with palm facing UP and fingers extending toward the LEFT, as if explaining something. The other hand rests on the desk. Both eyes remain visible.

ROW 3, BOTTOM, all four CHATTING TO SCREEN RIGHT: the same friendly conversation, now facing the opposite direction. Each seated person turns head and upper torso into a clear three-quarter view toward the RIGHT edge of the image. In every cell the nose points right and both pupils look horizontally to the RIGHT at an unseen friend at eye level. Bright cheerful open-mouth smile, mid-sentence. On the RIGHT side of each sprite show one hand at shoulder height with palm facing UP and fingers extending toward the RIGHT. The other hand rests on the desk. Both eyes remain visible. The laptop remains on the LEFT in all four bottom cells.

Make the opposing gazes and conversational gestures easy to read at 214 x 214 pixels. No front-facing chat poses, full profiles, closed eyes, raised arms over the head or waving hands. Fully opaque characters and furniture on true transparent alpha. Exactly twelve isolated complete desk-character sprites, one person per cell. No colleague drawn. No visible grid, speech bubbles, text, music notes, hearts, symbols, exclamation marks, question marks, papers, labels, logos, ground, background scene, shadow plates or watermark.

### 5 ~ 8번 (주황 포니테일 · 금발 안경 · 남흑색 양갈래 · 하늘색 머리)

Transparent background. Use case: stylized-concept. Asset type: transparent sprite atlas for a Windows desktop toy widget, cute chibi characters seated at desks with laptops. Edit the attached 4-by-3 sprite sheet in place. Preserve the entire top row and all twelve furniture sets. Replace the waving middle row and the sleeping bottom row with two OPPOSITE directions of a cheerful conversation pose. The four middle-row faces all look toward the LEFT edge of the image. The four bottom-row faces all look toward the RIGHT edge of the image.

Keep the SAME FOUR characters as the reference. Match each character's exact face, hairstyle, accessories, clothing, colors and scale, the polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework and soft painted shading. Keep the exact small warm wooden desk with both short legs, dark grey open laptop on the viewer's LEFT and brown chair, same size and placement in every cell in all three rows. The furniture never turns or flips.

One landscape 4:3 canvas, same layout as the reference. EXACTLY FOUR columns and THREE rows, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Within each square keep the desk centered, feet at 96% of cell height, content between 10% and 90% of cell width, top of the head at about 4% of cell height. Leave transparent clearance around each sprite, including the top of the hair, all fingertips and the feet of the bottom desks. Never crop, overlap or join cells. The sheet is sliced by a program.

Columns from left to right, same order in every row: (1) girl with a bright orange high ponytail, a green star hairclip, blue eyes, light freckles and a mint-green zip hoodie; (2) boy with fluffy blond hair, round amber-tinted glasses, warm brown eyes and a beige knit vest over a white collared shirt; (3) girl with long navy-black twin tails tied with white ribbons, violet eyes and a white blouse with a navy sailor collar; (4) boy with messy sky-blue hair, blue eyes, a small adhesive bandage on his cheek and a navy-and-orange varsity jacket.

ROW 1, top: same as the reference top row, typing on the laptop with both hands, focused gentle expression.

ROW 2, middle: ALL FOUR chatting toward the viewer's LEFT. Still seated, turn each head and upper torso to a clear left-facing three-quarter view, both eyes visible, nose pointing left, both pupils shifted left to look horizontally past the laptop at a friend at the next desk. Mouth open in a bright cheerful smile mid-sentence. On the LEFT side of each sprite just above the laptop, show one hand at shoulder level explaining, palm facing the ceiling, relaxed fingertips extending horizontally to the LEFT. The other hand rests on the desk. Keep the gesture low and natural.

ROW 3, bottom: ALL FOUR chatting toward the viewer's RIGHT. Reverse the direction of the PEOPLE ONLY. Turn each head and upper torso to a clear right-facing three-quarter view, both eyes visible, nose pointing right, both pupils shifted right to look horizontally away from the laptop at a friend at the next desk. Mouth open in a bright cheerful smile mid-sentence. On the RIGHT side of each sprite opposite the laptop, show one hand at shoulder level explaining, palm facing the ceiling, relaxed fingertips extending horizontally to the RIGHT. The other hand rests on the desk by the laptop. All four laptops remain on the viewer's LEFT.

Make the opposite directions easy to read at 214 x 214 pixels per sprite. No straight-ahead gaze in either conversation row. No hand above the head, no upright waving palms, no closed eyes. Fully opaque characters and furniture on true transparent alpha. Exactly 12 complete desk-character sprites, one person per cell, no second person. No speech bubbles, text, music notes, hearts, symbols, arrows, exclamation or question marks, papers, labels, logos, floor, background scene, shadow plates or watermark.

### 9 ~ 12번 (분홍 토끼귀 · 검은 삐죽머리 · 에메랄드 땋은 머리 · 곰귀 비니)

Transparent background. Use case: stylized-concept. Asset type: transparent sprite atlas for a Windows desktop toy widget, cute chibi characters seated at desks with laptops. Edit the attached 4-by-3 sprite sheet. Preserve the TOP ROW exactly as the registration reference. Replace the middle and bottom poses with two clearly opposite directions of friendly conversation. All four in the middle row look to screen LEFT. All four in the bottom row look to screen RIGHT. Do not reproduce the waving or sleeping poses.

Use the SAME FOUR characters as the attached sheet. Match their individual faces, hair, accessories, clothing, colors, scale, polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate linework and soft painted shading exactly. Keep the small warm wooden desk with two complete short legs, dark grey open laptop on the viewer's LEFT and brown chair fixed in their original positions, same design and size in all twelve cells.

One landscape 4:3 transparent PNG canvas, matching the reference layout (1448 x 1086, 362 x 362 per cell). EXACTLY FOUR columns and THREE rows, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Center each desk horizontally in its own square. Desk feet at 96% of cell height, content between 10% and 90% of cell width, top of head including ears or hat at about 4% of cell height. Keep a clear transparent gap around each whole sprite, including the topmost ears and hair, outermost fingertips and bottommost desk feet. Never crop, overlap or join cells. The sheet is sliced by a program.

Columns from left to right in EVERY row:
1. Girl with pastel-pink short wavy hair, pink eyes, a white bunny-ear headband and a pastel pink cardigan over a white tee.
2. Boy with spiky black hair, red eyes, red headphones around his neck and a black-and-red track jacket.
3. Girl with a long emerald-green side braid, green eyes, a small leaf hairpin and an oversized mustard-yellow hoodie.
4. Girl with a chestnut-brown curly bob, warm brown eyes, a brown bear-ear knit beanie and a cozy brown knit sweater.

ROW 1, top: same as the attached sheet's top row. Both hands typing on the laptop keyboard, eyes focused on the laptop, gentle concentrated expression.

ROW 2, middle: LEFT, LEFT, LEFT, LEFT. All four seated characters turn their heads and upper bodies to the viewer's LEFT in a clear three-quarter view, both eyes visible. Noses point left and both pupils look distinctly left, horizontally past the laptop at a neighbor off the LEFT edge of each cell. Bright open-mouth smiles mid-sentence. One hand on the LEFT side of the picture just above the laptop at shoulder height, palm facing up like a small tray, relaxed fingers extending horizontally LEFT in a friendly explaining gesture. The other hand rests on the desk.

ROW 3, bottom: RIGHT, RIGHT, RIGHT, RIGHT. All four seated characters turn their heads and upper bodies to the viewer's RIGHT in a clear three-quarter view, both eyes visible. Noses point right and both pupils look distinctly right, horizontally away from the laptop at a neighbor off the RIGHT edge of each cell. Bright open-mouth smiles mid-sentence. One hand on the RIGHT side of the picture at shoulder height, palm facing up like a small tray, relaxed fingers extending horizontally RIGHT in a friendly explaining gesture. The other hand rests on the desk. Keep every laptop on the viewer's LEFT, never mirror the furniture.

Make the conversational turns unmistakable even at 214 x 214 sprite size. No front-facing chatting poses, no full profiles, no waving, no raised hand above the head, no vertical stop gestures. Fully opaque characters and furniture on true transparent alpha. Exactly 12 complete desk-character sprites, one person per cell. The colleague is never drawn. No speech bubbles, text, music notes, hearts, symbols, exclamation or question marks, papers, labels, logos, ground, background scene, shadow plates, checkerboard pattern or watermark.

## 캐릭터 추가 8명 · 모두 여자 (0.3.7, 2026-12-21 KST)

사용자 요청(「캐릭터 8명 정도 더 · Codex 하청으로」 · 「다 여자로」)으로 Codex의 built-in 이미지 생성을 두 단계로 맡겼다. 1단계는 새 4명씩 두 장의 기본 세 자세(작업 · 손 들기 · 휴식)로, 기준 그림은 지금 그림판의 1 ~ 4번 4 × 3 칸과 기존 12명 한 줄(겹침 확인용), 앱 화면이다. 실제 표시 크기로 20명을 늘어놓아 보니 14번(연두 짧은 픽시 컷) · 20번(투톤 늑대컷)이 남자로 읽혀, 두 사람만 긴 머리로 바꿔 다시 맡겼다(네 명 시트를 다시 그리게 하고 그 사람의 열만 씀). 캐릭터마다 칸 경계에 닿지 않는 후보의 열을 골라 4 × 3 두 장으로 섞은 뒤, 2단계는 그 두 장을 `tools/add_characters.py`로 정렬한 칸을 기준 그림으로 붙여 권한 요청(0.3.2와 같은 지시) · 이야기(0.3.6과 같은 지시)를 4명씩 그리게 했다. 2단계 시트는 1행을 책상 맞춤용으로만 쓰고 2 · 3행을 쓴다. `tools/add_characters.py`가 그림판 13 ~ 20열로 붙였다(배율 0.963 ~ 0.995, 잘린 칸 0, 기존 12명 바이트 그대로). 아래는 고른 후보에 실제로 쓴 프롬프트 전문이다.

### 13 · 16번 기본 세 자세 (진홍 긴 머리 · 코발트 만두머리) — girls_A 후보 1

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute super-deformed (SD) anime characters using laptops at desks for a Windows desktop toy widget.

Use the attached sheet as the exact STYLE AND LAYOUT REFERENCE. Replace the four seated characters with FOUR NEW female characters across all three rows, preserving the reference's composition, poses, perspective, furniture and scale. Match its polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate fine outlines, glossy layered hair, softly blushed cheeks, detailed fabric and soft painted shading. The new sheet should look like a seamless extension of the same set.

One landscape 4:3 canvas. EXACT regular grid of 4 columns by 3 rows, twelve equal square cells, no visible grid lines. Each cell contains exactly one whole small warm wooden desk with rounded corners and two short visible legs, one dark grey laptop on the viewer's LEFT, one brown chair and one large-headed adorable anime office girl. Preserve the exact furniture design, size and placement from the reference in all twelve cells. Align the four desks on one level in each row. Within each square, desk feet at 96% of cell height, content between 10% and 90% of cell width, highest point of hair or accessory at about 4% of cell height. Leave transparent gutters on all sides. Keep even the buns, waving hands and bottom desk feet entirely inside their own cells. The program slices the image at exact quarters horizontally and exact thirds vertically.

Each COLUMN is one consistent identity, repeated vertically with identical hair, skin tone, accessories, outfit and size. From left to right:
1. Young woman with long straight deep crimson-red hair and a black ribbon headband, grey plaid jacket over a black turtleneck.
2. Girl with warm copper-tan skin, a short lime-green pixie cut and a yellow lightning-bolt hairclip, wearing a white-and-lime windbreaker.
3. Girl with very pale platinum-blonde long hair, the upper half gathered into one big high round bun with a pink scrunchie, the lower half flowing down long. White puff-sleeve blouse with a pink ribbon tie.
4. Girl with cobalt-blue hair styled into two round space buns with small white cloud hairclips, wearing a white lab coat over a cobalt-blue T-shirt.

Each ROW is one clear pose across all four columns, following the reference:
TOP ROW: All four typing on the laptop keyboard with both hands down, eyes open, focused gentle expressions.
MIDDLE ROW: All four smiling broadly with open happy mouths, each waving ONE hand beside her head on the viewer's right. Show the entire open palm facing the viewer, fingers spread and clearly legible, separate from the hair. Keep the other hand on the keyboard, desk and laptop exactly aligned with row one. All four raised hands must stay inside their own squares.
BOTTOM ROW: All four resting with eyes gently closed, both hands down beside the laptop, sleepy contented expressions.

Render exactly 12 complete fully opaque desk-character sprites on true transparent alpha, with transparent space under the desks. No floor, shadow plates, background scene, checkerboard graphic, labels, text, logos, floating symbols, speech bubbles, checkmarks or watermarks. No boys. Do not reuse the original cast's hair or costumes. No animal-ear headwear, headphones, glasses, star or leaf clips, white-ribbon pigtails, sailor collars, mustard or mint hoodies. No overlap or cropping.

### 15번 기본 세 자세 (백금발 똥머리) — girls_A 후보 2

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute super-deformed (SD) anime characters using laptops at desks for a Windows desktop toy widget.

Use the attached sheet as the exact STYLE AND LAYOUT REFERENCE. Replace the four seated characters with FOUR NEW female characters across all three rows, preserving the reference's composition, poses, perspective, furniture and scale. Match its polished Korean/Japanese chibi anime rendering, big sparkling eyes, two-head proportions, delicate fine outlines, glossy layered hair, softly blushed cheeks, detailed fabric and soft painted shading. The new sheet should look like a seamless extension of the same set.

One landscape 4:3 canvas. EXACT regular grid of 4 columns by 3 rows, twelve equal square cells, no visible grid lines. Each cell contains exactly one whole small warm wooden desk with rounded corners and two short visible legs, one dark grey laptop on the viewer's LEFT, one brown chair and one large-headed adorable anime office girl. Preserve the exact furniture design, size and placement from the reference in all twelve cells. Align the four desks on one level in each row. Within each square, desk feet at 96% of cell height, content between 10% and 90% of cell width, highest point of hair or accessory at about 4% of cell height. Leave transparent gutters on all sides. Keep even the buns, waving hands and bottom desk feet entirely inside their own cells. The program slices the image at exact quarters horizontally and exact thirds vertically.

Each COLUMN is one consistent identity, repeated vertically with identical hair, skin tone, accessories, outfit and size. From left to right:
1. Young woman with long straight deep crimson-red hair and a black ribbon headband, grey plaid jacket over a black turtleneck.
2. Girl with warm copper-tan skin, a short lime-green pixie cut and a yellow lightning-bolt hairclip, wearing a white-and-lime windbreaker.
3. Girl with very pale platinum-blonde long hair, the upper half gathered into one big high round bun with a pink scrunchie, the lower half flowing down long. White puff-sleeve blouse with a pink ribbon tie.
4. Girl with cobalt-blue hair styled into two round space buns with small white cloud hairclips, wearing a white lab coat over a cobalt-blue T-shirt.

Each ROW is one clear pose across all four columns, following the reference:
TOP ROW: All four typing on the laptop keyboard with both hands down, eyes open, focused gentle expressions.
MIDDLE ROW: All four smiling broadly with open happy mouths, each waving ONE hand beside her head on the viewer's right. Show the entire open palm facing the viewer, fingers spread and clearly legible, separate from the hair. Keep the other hand on the keyboard, desk and laptop exactly aligned with row one. All four raised hands must stay inside their own squares.
BOTTOM ROW: All four resting with eyes gently closed, both hands down beside the laptop, sleepy contented expressions.

Render exactly 12 complete fully opaque desk-character sprites on true transparent alpha, with transparent space under the desks. No floor, shadow plates, background scene, checkerboard graphic, labels, text, logos, floating symbols, speech bubbles, checkmarks or watermarks. No boys. Do not reuse the original cast's hair or costumes. No animal-ear headwear, headphones, glasses, star or leaf clips, white-ribbon pigtails, sailor collars, mustard or mint hoodies. No overlap or cropping.

### 14번 기본 세 자세 (연두 옆 포니테일, 다시 그림) — girls_A2 후보 2

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute SD characters using laptops at desks for a Windows desktop toy widget.

Use the attached 4-column, 3-row sheet as the STYLE AND LAYOUT REFERENCE. Replace the people in all twelve positions with FOUR NEW female characters, one identity per column. Match the reference's polished Korean/Japanese chibi anime rendering, two-head proportions, very large heads, big sparkling eyes, long eyelashes, fine brows, delicate clean linework, subtle blush, soft painted hair highlights and fabric shading. Preserve the reference camera angle, scale and framing, the exact small warm wooden desks with rounded edges and two short visible legs, the open dark grey laptops on the viewer's LEFT, and the brown chairs behind the girls. Each sprite must look like it belongs next to the reference sprites in the same app.

One landscape 4:3 canvas. EXACTLY FOUR COLUMNS across and THREE ROWS down, twelve equal SQUARE cells, no grid lines. Each square contains one complete separate girl sitting at one complete desk with one laptop and one chair. Keep the same size and relative position in every cell. In each square the top of the hair including buns, ribbon and clips is about 4% from the top, all content fits between about 10% and 90% of the width, tabletop at about 81% of the height and bottom of the desk feet at 96%. Leave clear transparent space around every sprite on all four sides, including above the top row and below the bottom row. Nothing clipped, touching or crossing a cell boundary. Keep all four desks aligned to a single baseline in each row. Equal spacing matters because a program slices the sheet.

Four consistent identities, left to right, repeated in exactly this order in EVERY row:
COLUMN 1: Young woman with long straight crimson-red hair, a black ribbon headband with a black bow, a grey plaid jacket over a black turtleneck.
COLUMN 2: Girl with warm copper-tan skin, long bright lime-green hair tied in a high side ponytail that cascades below her shoulder, a yellow lightning-bolt hairclip, long eyelashes, small gold stud earrings and a white-and-lime windbreaker. Keep her long side ponytail and tan complexion clear in each pose.
COLUMN 3: Girl with very pale platinum-blonde long hair, the upper half tied into a single big high bun with a pink scrunchie, the rest hanging long and loose. White puff-sleeve blouse with a pink ribbon tie.
COLUMN 4: Girl with cobalt-blue hair in two symmetrical round space buns, a small white cloud hairclip and a white lab coat over a cobalt-blue T-shirt.
Keep each girl's face, colors, hairstyle, accessories and clothing identical vertically. Make all four distinctly feminine and recognizable at small widget size.

ROW 1, all four WORKING: eyes open with gentle focused expressions, both hands down typing on the laptop keyboard.
ROW 2, all four WAVING: eyes open and big cheerful open-mouth smiles. Each girl raises exactly ONE hand beside her head on the viewer's right, waving with her entire open palm clearly visible, fingers spread, fully inside the square. The other hand stays down at the laptop. Desks and laptops stay exactly in place.
ROW 3, all four RESTING: both eyes gently closed with relaxed lashes, sleepy contented smiles, both hands resting down by the laptop. No raised hands in this row.

Opaque characters and furniture on true transparent PNG alpha. No ground plane, shadow pads, scenery, background fill, labels, text, logos, floating symbols, speech bubbles, checkmarks, watermarks or borders. No boys, boyish short hair, thick eyebrows, animal ears, headphones, hats, glasses, star or leaf hairpins, white ribbon pigtails, sailor collars, mustard or mint hoodies. Exactly 12 complete, separate desk-character sprites in a precise 4 by 3 grid.

### 17 ~ 19번 기본 세 자세 (청록 히메컷 · 산호 단발 베레모 · 캐러멜 땋은 머리) — girls_B 후보 1

Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of cute chibi girls working at laptops for a Windows desktop toy widget.

Use the attached 4-column by 3-row sheet as the exact STYLE AND LAYOUT REFERENCE. Keep the same framing and all twelve furniture sets in place. Replace the four original people with FOUR NEW female characters, all girls. Match the reference's polished Korean/Japanese chibi anime illustration, big sparkling eyes, two-head proportions, delicate tapered linework, soft painted shading, subtle blush, hair highlights, detailed fabric and warm wood. Match the reference's exact desk, dark grey laptop on the viewer's left and brown chair design, size, viewing angle and placement.

One landscape 4:3 canvas. EXACT strict regular grid of 4 columns by 3 rows. All 12 invisible cells are equal squares. No grid lines. Each cell contains exactly one entire small warm wooden desk with both feet, one open dark grey laptop, one brown chair and one large-headed adorable anime girl seated behind the desk. Keep the desk feet at 96% of each cell's height, content approximately between 10% and 90% of its width, and top of head including hats and hair accessories at about 4% of its height. Leave transparent gutters all around each sprite, including above the top row and below the bottom row. Nothing clipped or crossing any cell boundary. Desk heights and horizontal positions must match the template in every row. Strict equal placement matters because the sheet is sliced by a program.

Four consistent identities, in this exact order from left to right in EVERY row:
Column 1: Girl with long straight turquoise hair in a hime cut, blunt straight bangs and sharply cut straight side locks, red camellia flower hairpin, navy sweater with a white shirt collar.
Column 2: Girl with a coral-peach bob with blunt straight bangs, a rust-red beret, an olive pinafore dress with visible straps over a striped tee.
Column 3: Girl with deep brown skin and honey-caramel hair in two low braids, a yellow bandana headband and a denim jacket.
Column 4: Girl with a layered two-tone wolf cut, charcoal grey on top with vivid hot magenta underneath, small silver hoop earrings and an oversized black hoodie with magenta drawstrings.

Keep each girl's face, hair, skin tone, accessories, clothes and scale identical down her column. Follow the reference poses precisely.
ROW 1, working: All four have eyes open and focused gentle expressions, both hands down typing on their laptop keyboards.
ROW 2, finished: All four smile brightly with open mouths and raise ONE hand cheerfully beside their heads on the viewer's right, waving with an open palm clearly facing the viewer. The whole raised hand including fingertips stays inside its own cell, clearly visible. The other hand remains at the laptop. Do not move the desks or laptops.
ROW 3, resting: All four have both eyes gently closed, sleepy contented little smiles and both hands lowered to rest by the laptop.

Exactly 12 complete desk-character sprites. Fully opaque characters and furniture on true transparent alpha. No ground, shadow plates, background scene, labels, text, logos, symbols, speech bubbles, checkmarks or watermark. No boys, animal-ear headwear, headphones, round glasses, star clips, leaf clips, white ribbons on pigtails, sailor collars, mustard hoodies or mint hoodies.

### 20번 기본 세 자세 (투톤 긴 머리, 다시 그림) — girls_B2 후보 1

Reference: ref/style_reference_characters.png
transparent_background: true
Prompt:
Transparent background. Use case: stylized-concept. Asset type: a transparent sprite atlas of adorable SD chibi girls using laptops at desks for a Windows desktop toy widget.

Use the supplied transparent sheet as the exact STYLE AND LAYOUT TEMPLATE. Replace its four people in all three rows with the FOUR NEW GIRLS described below. Preserve the reference's polished Korean/Japanese chibi anime rendering, two-head proportions, very large expressive sparkling eyes, long delicate eyelashes, fine dark colored outlines, soft painted shading, subtle blush, glossy hair highlights, and detailed fabric. Keep the same viewing angle, poses, head sizes and furniture. All four girls must read distinctly even when a cell is displayed at 214 x 214.

One landscape 4:3 transparent PNG. Exactly FOUR columns across and THREE rows down, 12 sprites. Use an invisible regular grid of identical SQUARE cells like the reference. Each cell contains exactly one complete seated girl, one warm wooden desk with a softly rounded top and two short visible feet, one open dark grey laptop on the viewer's LEFT, and one brown chair behind her. Repeat the reference furniture in exactly the same design, size and position within every cell. Place the top of the head including hair, hat or accessories at about 4% of cell height, the tabletop at about 81%, and the bottom of both desk feet at 96%. Keep the complete silhouette including hands between about 10% and 90% of cell width. Leave clear transparent gutters around each sprite on all four sides. No part may touch another sprite, cross a cell boundary or be cropped at the canvas edges. No extra outer padding. The sheet will be sliced by a program.

Lock each new identity to its own column from top to bottom. In every row the SAME four girls appear in this order from left to right:
COLUMN 1: Girl with long straight turquoise hair in a hime cut, blunt straight bangs and sharply cut cheek-length sidelocks, a red camellia flower hairpin, navy sweater with a white shirt collar.
COLUMN 2: Girl with a coral-peach bob with straight bangs, rust-red beret and an olive pinafore dress with visible straps over a striped tee.
COLUMN 3: Girl with deep brown skin, honey-caramel hair in two LOW braids, a yellow bandana headband and a blue denim jacket. Keep her deep brown skin tone consistent on face and hands.
COLUMN 4: Girl with long layered two-tone hair falling well past her shoulders, charcoal grey outer hair and clearly visible hot magenta inner layers, long eyelashes, small silver hoop earrings and an oversized black hoodie with magenta drawstrings.

Keep the faces, hair, accessories, skin tones, clothes, scale and furniture consistent down each column. Only the action and expression change by row.
TOP ROW: All four girls typing with BOTH hands down on their laptop keyboards, eyes open, focused gentle expressions.
MIDDLE ROW: All four girls smiling broadly with eyes open, each waving exactly ONE hand up beside her head on the viewer's right, palm facing the viewer, fingers clearly visible and fully inside her cell. Keep the other hand down at the keyboard. Keep the desks and laptops aligned exactly as in the top row.
BOTTOM ROW: All four girls resting with both eyes gently closed, sleepy contented smiles and both hands down by the laptop. Keep all four desks complete to the bottom of both feet.

Fully opaque characters and furniture on genuine transparent alpha. No drawn checkerboard, colored backdrop, floor, shadow plates, scenery, grid lines, labels, text, logos, symbols, speech bubbles, checkmarks or watermark. No extra characters. No boys, boyish short cuts, heavy eyebrows, animal-ear headwear, headphones, glasses, star or leaf hairpins, white hair ribbons, sailor collars, mustard or mint hoodies. Exactly twelve complete separated desk sprites.

### 13 ~ 16번 권한 요청 — perm_A 후보 1

referenced_image_paths: ["ref/current_sheet.png"]
transparent_background: true

Transparent background. Use case: stylized-concept. Asset type: a cute chibi SD character sprite atlas for a Windows desktop widget, with the characters sitting at desks using laptops. Edit the attached transparent 4-by-3 sprite sheet in place. Keep the entire top row as the registration reference. Change the poses in the middle and bottom rows to two frames of the same two-handed action of presenting a paper document for permission. The four women and girls are exactly the SAME FOUR characters as in the attached sheet. Preserve each face, eye color, hair length, hairstyle, accessories, skin tone, outfit, colors, silhouette and scale. Closely match the original polished Korean/Japanese chibi anime art, big sparkling eyes, two-head proportions, delicate colored linework, fine hair highlights and soft painted shading.

One 4:3 landscape PNG canvas like the 1448 x 1086 reference. EXACTLY FOUR columns and THREE rows, twelve equal square cells, no visible grid. Each cell contains one entire isolated desk, laptop, chair and character. Keep the exact small warm wooden desk with two short legs, open dark grey laptop on the viewer's left and brown chair, same size and placement in every cell of all three rows. Desk feet at 96% of cell height, content approximately between 10% and 90% of cell width, top of hair including buns and ribbons at about 4% of cell height. Leave clear transparent gaps between sprites at every cell boundary including above the hair and below the desk feet. Keep paper and hands completely inside each square. Never crop, overlap or connect sprites. The sheet is sliced by a program.

Columns, left to right, in ALL THREE rows, exactly as in the attached sheet:
1. Young woman with long straight crimson-red hair, black ribbon headband with a large black bow, grey plaid jacket over a black turtleneck.
2. Girl with warm tan skin and long lime-green hair tied in a high side ponytail that falls past her shoulder, yellow lightning-bolt hairclip, long eyelashes, small gold stud earrings, white-and-lime windbreaker. Keep her long ponytail visible.
3. Girl with very pale platinum-blonde long hair in a big half-up bun with a pink scrunchie, the rest flowing down, white puff-sleeve blouse with a pink ribbon tie.
4. Girl with cobalt-blue hair in two round space buns with small white cloud clips, white lab coat over a cobalt tee.

ROW 1, top: all four exactly as in the reference top row, typing on the laptop with both hands, focused gentle expressions, no papers.

ROW 2, middle, asking permission: in all four cells she faces the viewer with hopeful, slightly pleading eyes, eyebrows raised a little and a small shy closed-mouth smile. She presents ONE small plain white rectangular sheet of paper to the viewer with BOTH hands low in front of her chest, just below her chin, above the desk and clear of the laptop. Show two distinct little hands visibly gripping opposite edges of the same sheet, one on the left edge and one on the right edge, fingertips wrapping onto the front. The sheet faces the viewer and has only a few short faint grey straight horizontal rules, no writing.

ROW 3, bottom, asking permission with the document raised HIGHER: in all four cells she leans slightly forward with wide open eager eyes, mouth slightly open, looking directly at the viewer. Move the SAME sheet and BOTH hands clearly UP beside her cheek on the viewer's right, top of paper at eye level. Keep the eyes and mouth visible. Show one hand gripping each side of the paper, both hands raised together, neither hand on the keyboard. Keep the same size, white color and faint grey rules on the paper as in row 2. Keep the rest of the scene registered to row 2. Leave a clear gap under the raised document so its change in height reads at 214 x 214 per sprite.

Exactly 12 complete desk-character sprites, exactly eight papers confined to the middle and bottom rows. Fully opaque characters, white papers and furniture on true transparent alpha. No text, letters, numbers, seals, labels, logos, symbols on the paper, exclamation or question marks, speech bubbles, checkmarks, watermark, ground, background scene, shadow plates or grid lines. No waving, no single-handed paper poses, no extra hands, no sleeping faces.

### 17 ~ 20번 권한 요청 — perm_B 후보 1

Transparent background. Use case: stylized-concept. Asset type: a transparent PNG sprite atlas for a Windows desktop toy widget, cute SD chibi characters seated at desks with laptops. Edit the attached 4-by-3 sprite sheet. Preserve its top row and replace the gestures and expressions in the lower two rows with two frames of presenting a white document for approval. The attached sheet is the exact character and layout reference. Use the SAME FOUR girls, same faces, eye colors, hairstyles, hair lengths, accessories, clothing, colors, scale, and polished Korean/Japanese chibi anime rendering with big sparkling eyes, two-head proportions, delicate linework and soft painted shading.

Keep the original landscape 4:3 canvas layout (reference 1448 x 1086, 362 x 362 per cell). EXACTLY FOUR columns and THREE rows, twelve equal square cells. No visible grid. Each cell contains one complete isolated sprite with its own entire small warm wooden desk, open dark grey laptop on the viewer's left, brown chair and one seated girl. Copy the furniture design, size and placement from the reference in all twelve cells. Within each square keep the desk feet at 96% of cell height, the content between about 10% and 90% of cell width, and the top of the head including accessories at about 4% of cell height. Leave transparent space around every sprite on all sides. Keep every hand, paper, hair tip, hat, desk leg and accessory fully inside its own cell. Never crop, connect or overlap cells. The sheet will be sliced by a program.

Columns from left to right, same girl down each column:
1. Girl with long straight turquoise hair in a hime cut, blunt bangs and straight side locks, red camellia hairpin, navy sweater with a white collar.
2. Girl with a coral-peach bob with straight bangs and a rust-red beret, olive pinafore dress over a striped tee.
3. Girl with deep brown skin and honey-caramel hair in two low braids with a yellow bandana headband, denim jacket.
4. Girl with long layered two-tone hair past her shoulders, charcoal grey on top with hot magenta underneath, long eyelashes, small silver hoop earrings, oversized black hoodie with magenta drawstrings. Keep her hair long.

ROW 1, TOP — match the reference top row. All four girls typing on the laptop with both hands on the keyboard, focused gentle expressions. No paper in this row.

ROW 2, MIDDLE — asking permission, low pose. All four girls turn to the viewer with hopeful, slightly pleading eyes, gently raised eyebrows and a small shy closed-mouth smile. Each holds ONE small white sheet of paper upright in front of her CHEST just below her chin with BOTH hands, presenting its front to the viewer for approval. Two distinct visible hands grip opposite edges of the same page, small fingers curled over the front. Show a plain white page with only a few faint, straight light grey horizontal lines. Keep the page clearly visible beside the laptop, easy to recognize at 214 x 214 pixels.

ROW 3, BOTTOM — asking permission, HIGH pose. For each of the four girls lift the SAME page with BOTH hands together UP and to the viewer's right BESIDE HER FACE, the top of the page now at eye level and the page alongside her cheek. The change in height from chest to cheek must be obvious. Both arms rise, one forearm reaching across the body so that one visible hand grips each side of the page. Keep both hands off the keyboard. Lean slightly forward, eyes wide and eager, mouth a little open in an enthusiastic appeal. Keep her face visible. Same paper size, shape and faint lines as the middle row. Keep the paper and hands fully inside the cell. The laptop, chair and desk remain stationary across all three rows.

Exactly 12 complete desk-character sprites, with exactly eight two-handed paper poses in the lower two rows. Fully opaque characters, papers and furniture on true transparent alpha. No waving or one-handed poses, no sleeping. No letters, words, numbers, stamps, logos, icons, symbols, speech bubbles, checkmarks, exclamation marks, question marks, labels, watermark, floor, background scenery, shadow plates or drawn checkerboard.

### 13 ~ 16번 이야기 — talk_A 후보 2

Cute chibi characters seated at desks using laptops, transparent PNG sprite atlas for a Windows desktop toy widget. Use case: stylized-concept. Use the attached 4-by-3 sprite sheet as the exact visual and layout reference. Produce ONE landscape 4:3 sheet with the SAME FOUR female characters. Preserve the first row and all twelve furniture setups. Redraw the characters in rows 2 and 3 in two OPPOSITE conversational poses. The reference's waving and sleeping poses are replaced entirely.

EXACTLY FOUR columns by THREE rows, twelve equally sized square cells, no visible grid. Each cell contains one complete isolated character seated in a brown chair at the same small warm wooden desk, with the same open charcoal grey laptop on the viewer's LEFT. Keep the exact desk, chair and laptop design, orientation, size and placement in every cell, including the bottom row. Only the people turn. Align each desk centrally under its character. The sheet will be sliced at the exact quarter-widths and third-heights. Within each square, place the desk feet at 96% of cell height, content between about 10% and 90% of cell width, top of the hair including buns at about 4% of cell height. Leave clear transparent space on every side of every sprite. Keep hair, hands, accessories and both desk feet fully inside each cell. No touching, overlap, cropping or joining between cells.

Keep the reference's faces, hair lengths, hairstyles, accessories, outfits, colors and scale exactly. Match the polished Korean/Japanese chibi anime illustration, two-head proportions, large sparkling eyes, delicate clean linework, glossy strands of hair, softly painted shading and blush. The same person appears three times down each column, in this exact left-to-right order:
1. Young woman with long straight crimson-red hair, black ribbon bow headband, grey plaid jacket over a black turtleneck.
2. Girl with warm tan skin and long lime-green hair tied in a high side ponytail cascading well below her shoulder, yellow lightning-bolt hairclip, long eyelashes, small gold stud earrings, white-and-lime windbreaker. Keep her long ponytail in every pose.
3. Girl with very pale platinum-blonde long hair, half up in a big bun with a pink scrunchie, remaining long hair down her back, white puff-sleeve blouse with a pink ribbon tie.
4. Girl with cobalt-blue hair in two round space buns with small white cloud clips, white lab coat over a cobalt tee.

ROW 1, TOP: Match the attached top row. All four typing on the laptop with both hands, eyes on the laptop, focused gentle expressions.

ROW 2, MIDDLE: All FOUR look to the viewer's LEFT and chat. Each turns her head and upper body to a clear left-facing three-quarter view, both eyes visible, pupils looking horizontally LEFT past the laptop at an unseen friend at eye level. Bright open-mouth smile mid-sentence. Her friendly explaining hand is on the LEFT side of the image within her cell, just above the laptop at shoulder height, palm facing UP like a little tray, fingers extending horizontally LEFT. The other hand rests on the desk.

ROW 3, BOTTOM: All FOUR look to the viewer's RIGHT and chat. Each turns her head and upper body to a clear right-facing three-quarter view, both eyes visible, pupils looking horizontally RIGHT away from the laptop at an unseen friend at eye level. Bright open-mouth smile mid-sentence. Her friendly explaining hand is on the RIGHT side of the image within her cell at shoulder height, palm facing UP like a little tray, fingers extending horizontally RIGHT. The other hand rests on the desk. The laptop stays on the LEFT in front of her. Do not mirror the furniture.

Make the opposite head turns, sideways gazes and palm-up gestures unmistakable even at small widget size. Exactly 12 complete desk-character sprites, one person per cell. Fully opaque characters and furniture on true transparent alpha. No front-facing chat poses, closed eyes, waving, upright greeting palms or hands above the head. No extra people, speech bubbles, text, music notes, hearts, floating symbols, exclamation or question marks, papers, labels, logos, ground, background scene, shadow plates, checkerboard or watermark.

### 17 ~ 20번 이야기 — talk_B 후보 1

Reference: ref/current_sheet.png
transparent_background: true

Transparent background. Create a single transparent PNG sprite sheet for a desktop widget showing cute SD chibi characters seated at desks with laptops. Use case: stylized-concept. Edit the attached 4-by-3 sprite sheet. Preserve the top row and all twelve furniture setups. Redraw the poses of the four girls in the middle and bottom rows to show them cheerfully conversing with an unseen neighbor. The key visual difference is a strong sideward gaze and an open palm to SCREEN LEFT across the entire middle row, and to SCREEN RIGHT across the entire bottom row. Directions always mean the viewer's screen.

Keep the attached sheet's exact 4:3 landscape composition, 1448 x 1086 pixels, FOUR equal columns and THREE equal rows of square cells, 12 separate complete sprites, no visible grid. Each cell is 362 x 362. Center the desks at 12.5%, 37.5%, 62.5% and 87.5% of the full canvas width. Keep each sprite within its own square, from approximately 10% to 90% of the cell width, hair or hat top at about 4% of the cell height, desk feet at 96%. Keep clear transparent margins on all four sides of every sprite, including hair, hats, fingertips and desk legs. No cropping or touching between cells. A program will slice the sheet evenly.

Use the SAME FOUR girls as in the reference, one girl per cell. Preserve each face, eye shape and color, hair length and style, ornament, skin tone, clothing, scale and proportions exactly. Match the polished Korean/Japanese chibi anime illustration, large sparkling eyes, two-head proportions, delicate outlines, finely painted hair highlights, soft shading and fabric detail. The same girl repeats vertically in each column in this order from left to right:
Column 1: long straight turquoise hime-cut hair with blunt bangs and straight sidelocks, red camellia hairpin with green leaves, blue eyes, navy knit sweater with a white collar.
Column 2: coral-peach bob with straight bangs, rust-red beret, pink eyes, olive pinafore dress over a striped tee.
Column 3: deep brown skin, honey-caramel hair in two low braids, knotted yellow bandana headband, amber eyes, denim jacket.
Column 4: long layered two-tone hair flowing past her shoulders, charcoal grey on top and vivid hot magenta underneath, long eyelashes, pink eyes, small silver hoop earrings, oversized black hoodie with magenta drawstrings. Keep her long hair.

TOP ROW, all four typing: reproduce the attached sheet's top row. Both hands at the keyboard, gently focused on the laptop. This row is the alignment reference.

MIDDLE ROW, all four girls talking toward the LEFT edge of the image: turn each head and upper body to a clear three-quarter view facing SCREEN LEFT. Nose and both pupils point distinctly LEFT at a neighbor at eye level, looking past and above the laptop. Bright open-mouth smile mid-sentence. On the LEFT side of each face, just above the laptop lid at shoulder height, extend one hand toward the LEFT, palm facing upward, fingers together loosely outstretched to the LEFT as if explaining something. Other hand rests on the desk to the right of the laptop. All four faces look left, both eyes visible.

BOTTOM ROW, all four girls talking toward the RIGHT edge of the image: turn each head and upper body to a clear three-quarter view facing SCREEN RIGHT. Nose and both pupils point distinctly RIGHT at a neighbor at eye level, away from the laptop. Bright open-mouth smile mid-sentence. On the RIGHT side of each face at shoulder height, extend one hand toward the RIGHT, palm facing upward, fingers together loosely outstretched to the RIGHT in a friendly explaining gesture. Other hand rests on the desk near the keyboard. All four faces look right, both eyes visible.

Only the girls turn. Keep the exact same small warm wooden desk, dark grey open laptop on the viewer's LEFT and brown chair in the exact same positions, size and orientation in every cell of all three rows. Never mirror the furniture. Make the chatting directions easy to read at 214 x 214 per sprite. No front-facing chatting, full profiles, closed eyes, waving, palm facing the viewer, or hands raised above the head. No second person in any cell. No speech bubbles, text, symbols, music notes, hearts, exclamation or question marks, paper, labels, logos, watermark, floor, scenery, cast shadow plates or graphic backdrop. Fully opaque characters and furniture on true transparent alpha, with completely clear space between the 12 sprites.
