# Laboratori 2 – Komponentët e Windows Forms dhe ngjarjet

**Studenti:** Vasian Peçi  
**Lënda:** Programimi i Avancuar  
**Viti akademik:** 2026–2027

## Përshkrimi

Qëllimi i laboratorit është krijimi i një forme regjistrimi për studentët duke përdorur komponentët bazë të Windows Forms dhe ngjarjet e tyre, si dhe validimi i të dhënave dhe përditësimi i progresit në kohë reale.

## Hapat

1. Krijimi i projektit RegjistrimStudenti në Visual Studio dhe vendosja e komponentëve TextBox, RadioButton, GroupBox, CheckBox, ProgressBar, Label, Button dhe ListBox në formë.

2. Krijimi i klasës Studenti me properties për emrin, mbiemrin, email, moshën, nivelin e studimeve, interesat dhe pranimin e kushteve.

3. Përdorimi i ngjarjes KeyPress për të lejuar vetëm shkronja në emër dhe mbiemër dhe vetëm numra në moshë. Me anë të ngjarjes Validating kontrollohen fushat e detyrueshme, formati i email dhe mosha nga 16 deri në 100 me int.TryParse. Gabimet shfaqen me ErrorProvider.

4. Përdorimi i ngjarjeve TextChanged dhe CheckedChanged me një handler të përbashkët dhe parametrin sender. Metoda PerditesoProgresin() përditëson përqindjen e plotësimit dhe ngjyrën e Label-it. Butoni Regjistro aktivizohet kur pranohen kushtet.

5. Përdorimi i ngjarjes Click për butonat Regjistro dhe Pastro. Butoni Regjistro kontrollon fushat me ValidateChildren(), nivelin e studimeve dhe numrin e interesave. Nëse të dhënat janë të sakta, studenti ruhet si objekt ne nje liste, shfaqet në ListBox dhe forma pastrohet. Butoni Pastro kërkon konfirmim me MessageBox (Yes/No).

6. Përdorimi i ngjarjes Load për konfigurimin fillestar të formës dhe ToolTip. Vendosja e rendit të fushave me TabIndex dhe konfigurimi i AcceptButton për Regjistro dhe CancelButton për Pastro.

7. Përdorimi i ngjarjes FormClosing për të kontrolluar nëse ka të dhëna të paruajtura. Nëse përdoruesi nuk konfirmon mbylljen e formës, ajo anulohet me e.Cancel.


## Rezultati

Programi mundëson regjistrimin e studentëve, shfaq gabimet në fushat e plotësuara gabim dhe përditëson progresin nga 0 deri në 100%. Ngjyra e përqindjes është e kuqe nën 50%, portokalli nga 50% deri nën 100% dhe jeshile në 100%. Për regjistrim kërkohet zgjedhja e një niveli studimesh, të paktën dy interesa dhe pranimi i kushteve. Studentët e regjistruar shfaqen në ListBox.

## Pamje ekrani

![[Screenshot 2026-12-04 001749.png]]

![[Screenshot 2026-12-04 001814.png]]

![[Screenshot 2026-12-04 001909.png]]

![[Screenshot 2026-12-04 001940.png]]

![[Screenshot 2026-12-04 002002.png]]

![[Screenshot 2026-12-04 002014.png]]