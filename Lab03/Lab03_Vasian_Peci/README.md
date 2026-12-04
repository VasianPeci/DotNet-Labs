# Laboratori 3 – Lëvizja e një Label në VB.NET dhe CSharp

**Studenti:** Vasian Peçi  
**Lënda:** Programimi i Avancuar  
**Viti akademik:** 2026–2027

## Përshkrimi

Qëllimi i laboratorit është ndërtimi i të njëjtit aplikacion Windows Forms në gjuhët C# dhe VB.NET dhe krahasimi i sintaksës, ngjarjeve dhe tipeve të të dhënave ndërmjet tyre.

## Implementimi

Aplikacioni mundëson lëvizjen horizontale dhe vertikale të një Label-i nëpërmjet dy butonave. Hapi i lëvizjes përcaktohet nga përdoruesi me anë të komponentit NumericUpDown.

Në çdo klikim të butonave të lëvizjes gjenerohet një ngjyrë e rastësishme për tekstin e Label-it. Pozicioni aktual dhe ngjyra në formatin hexadecimal afishohen në një Label statusi.

Për kufizimin e lëvizjes është zgjedhur metoda wrap. Kur Label-i tenton të kalojë kufirin e formës, ai rikthehet në anën tjetër. Për llogaritjen e kufijve përdoret ClientSize.

## Krahasimi i sintaksës

| Koncepti                              | C#                  | VB.NET                          |
| ------------------------------------- | ------------------- | ------------------------------- |
| Deklarimi i variablit                 | int p = 0;          | Dim p As Integer = 0            |
| Tipi boolean                          | bool                | Boolean                         |
| Lidhja e ngjarjeve                    | +=                  | Handles                         |
| Metodë pa kthim vlere                 | void                | Sub                             |
| Metodë me kthim vlere                 | int Pozicioni()     | Function Pozicioni() As Integer |
| Kushti                                | if (kushti)         | If kushti Then                  |
| Operatori logjik AND me short-circuit | &&                  | AndAlso                         |
| Operatori i mosbarazimit              | !=                  | <>                              |
| Pjesëtimi i plotë                     | / me numra të plotë |                                 |
| Referenca e objektit aktual           | this                | Me                              |
| Bashkimi i stringjeve                 | +                   | &                               |
| Konvertimi në integer                 | (int)               | CInt()                          |
| Përfundimi i instruksionit            | ;                   | Fundi i rreshtit                |
| Përcaktimi i bllokut                  | Kllapat gjarpërore  | End If, End Sub, End Function   |

## Ngjarjet e përdorura

- Click – realizon lëvizjen dhe rivendosjen e Label-it.

- Load – vendos Label në qendër gjatë ngarkimit të formës.

- Resize – rillogarit qendrën kur ndryshojnë përmasat e formës.


## Rezultati

Të dy projektet implementojnë të njëjtën logjikë për lëvizjen e Label-it, ndryshimin e ngjyrës, afishimin e koordinatave dhe rivendosjen në qendër të formës.


## Pamje ekzekutimi

#### CSharp
![[Screenshot 2026-12-04 200447.png]]

![[Screenshot 2026-12-04 200507.png]]

![[Screenshot 2026-12-04 200521.png]]

![[Screenshot 2026-12-04 200531.png]]


#### Visual Basic

![[Screenshot 2026-12-04 203203.png]]

![[Screenshot 2026-12-04 203216.png]]

![[Screenshot 2026-12-04 203223.png]]

![[Screenshot 2026-12-04 203229.png]]