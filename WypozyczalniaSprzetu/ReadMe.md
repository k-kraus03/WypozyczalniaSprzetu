# Wstęp

Założenia:  System służący do kontrolowania wypożyczeń sprzętu IT na uczelni.

Rodzaje sprzętu: laptop, kamera, monitor

Rodzaje użytkowników: uczeń, pracownik

Ustalenie maksymalnej, możliwej liczby aktywnych wypożyczeń, w zależności od typu użytkownika

Możliwość rezerwowania sprzętu w wybranych terminach

Uniemożliwienie dokonanie rezerwacji, która konfliktuje z inną rezerwacją

Możliwość zablokowania sprzętu, aby nie dało się go wypożyczyć

Naliczanie kar za spoźnienia w oddaniu sprzętu

Raportowanie - wyświetlanie aktulnych wypożyczeń, itp.

# Architektura

Kod został podzielony na modele, serwis oraz warste prezentacji (Program.cs).

Modele reprezentują rzeczywiste przedmioty lub ludzi: Monitor, Uczeń.

Serwisy odpowiadają za logike biznesową - Rental.cs - logika wypożyczania sprzętu przez osobe.

## Single Responsibility Principle

Przykład: RentalService zajmuje się wyłącznie logiką i walidacją. 
Z kolei Program.cs zajmuje się wyłącznie wypisywaniem tekstów w konsoli. 
Klasy modelisłużą tylko do przechowywania danych.

## Kohezja

Przykład: Klasa Rental odpowiada za wszystko związane z wypożyczeniami i nie potrzebuje dodatkowej pomocy
do np. zamknąć swój status i naliczyć kare dzięki metodzie MarkAsReturned().

## Coupling

Przykład: RentalService przyjmuje jako parametr abstrakcyjną klasę Person. 
Serwis nie musi wiedzieć, czy obsługuje Studenta, czy Pracownika. Po prostu pyta obiekt o jego właściwość MaxRentals

# Uruchomienie

Aby uruchomić projekt, otwórz go w środowisku IDE, np. Rider, i uruchom plik Program.cs.