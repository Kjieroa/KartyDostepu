
# Rejestracja uczestników i karty dostępu

## Opis projektu
Aplikacja desktopowa WPF napisana w języku C#, służąca do rejestracji uczestników szkolenia w pracowni komputerowej oraz generowania indywidualnych kodów dostępu.

## Technologie
- C#
- WPF
- XAML
- .NET
- Visual Studio

## Funkcjonalności
- Rejestracja uczestników.
- Wybór roli uczestnika (Uczeń, Nauczyciel, Gość).
- Ustawianie liczby dni dostępu.
- Nadawanie uprawnień administracyjnych.
- Przyznawanie dostępu do sieci LAN.
- Generowanie indywidualnych kodów dostępu.
- Kopiowanie kodu do schowka.
- Wyświetlanie wygenerowanych kart.
- Podgląd szczegółów karty.
- Usuwanie wybranych kart.
- Eksport kart do pliku TXT.

## Struktura projektu
- MainWindow.xaml – interfejs użytkownika.
- MainWindow.xaml.cs – logika aplikacji i obsługa zdarzeń.
- AccessCard.cs – klasa przechowująca dane karty dostępu.
- testy.txt – dokumentacja testów.

## Format kodu dostępu
Kod składa się z:
- Dwóch pierwszych liter imienia.
- Dwóch pierwszych liter nazwiska.
- Myślnika.
- Czterech losowych cyfr.

Przykład: JANO-4829

Jeśli nazwisko nie zostało podane, brakujące znaki są uzupełniane literą X.

## Walidacja danych
- Imię i nazwisko nie może być puste.
- Liczba dni musi być liczbą całkowitą z zakresu 1–365.
- Niepoprawne dane powodują wyświetlenie komunikatu ostrzegawczego.

## Zapis danych
Wygenerowane karty są zapisywane do pliku karty_dostepu.txt.

## Uruchomienie aplikacji
1. Otworzyć projekt w Visual Studio.
2. Skompilować projekt.
3. Uruchomić aplikację za pomocą F5.

## Autor
Projekt wykonany w ramach treningu egzaminacyjnego INF.04.
