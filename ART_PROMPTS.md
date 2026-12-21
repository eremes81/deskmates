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
