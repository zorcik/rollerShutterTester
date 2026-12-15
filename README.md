# Roller Shutter Tester

Aplikacja desktopowa dla systemu Windows (**.NET 8 / Windows Forms**, Visual Studio 2022) służąca do testowania, sterowania i diagnostyki sterownika rolet zewnętrznych opartego na **ESP32-C3** z komunikacją **Modbus RTU / RS-485**.

---

## 1. Możliwości programu

- **Dwa tryby połączenia z magistralą RS-485:**
  - **Port COM (Modbus RTU)** — bezpośrednie połączenie przez konwerter USB↔RS-485 (domyślnie `9600 baud, 8N1`, z odświeżaniem listy portów COM).
  - **Sieć (Modbus TCP/IP)** — połączenie przez bramkę Ethernet/Wi-Fi↔RS-485 (domyślnie `192.168.8.25`, port `8887`). Dodatkowo dostępny tryb **RTU over TCP** dla transparentnych serwerów portu szeregowego.
- **Sterowanie roletą (komendy Modbus `HR 0`):**
  - **▲ GÓRA (OPEN)** — pełne otwarcie (`HR 0 = 2`)
  - **▼ DÓŁ (CLOSE)** — pełne zamknięcie (`HR 0 = 4`)
  - **■ STOP** — natychmiastowe zatrzymanie ruchu lub przerwanie kalibracji (`HR 0 = 0`)
  - **⚙ KALIBRACJA** — uruchomienie procedury automatycznej kalibracji czasów `UP_TIME` / `DOWN_TIME` (`HR 0 = 6`)
- **Pozycjonowanie (`HR 2`)** — ustawianie zadanej pozycji `0–100%` (z kompatybilnością wsteczną dla starszego firmware bez auto-czyszczenia `HR 2`).
- **Zmiana adresu Modbus (`HR 4`)** — zapis nowego adresu slave (`50–80`) do EEPROM urządzenia (z potwierdzeniem i automatycznym przełączeniem adresu w aplikacji po restarcie sterownika).
- **Podgląd stanu i sensorów na żywo:**
  - aktualny stan urządzenia (`STOP`, `OTWIERANIE`, `OTWARTA`, `ZAMYKANIE`, `ZAMKNIĘTA`, `KALIBRACJA`),
  - aktualna estymowana pozycja (`0–100%`) z paskiem postępu,
  - skalibrowane czasy `UP_TIME` i `DOWN_TIME` (w sekundach oraz jednostkach 100 ms),
  - odczyt **czujników prądu ACS712** dla kanałów **UP (GPIO 4)** i **DOWN (GPIO 0)** — wartość peak-to-peak ADC (`pp`) oraz flagi statusu (`ACS zainstalowany`, `Prąd płynie`, `Startup grace`, `Krańcówka`).
- **Log komunikacji** — dziennik wysłanych komend, zdarzeń połączenia i błędów z dokładnością do milisekund.

---

## 2. Jak działa aplikacja

### Połączenie i odpytywanie (polling)
1. Po kliknięciu **Połącz** aplikacja otwiera wybrany kanał komunikacji (port szeregowy `ModbusRtuClient` lub gniazdo TCP `ModbusTcpClient`) z domyślnym czasem oczekiwania na odpowiedź **2500 ms**.
2. Uruchamiany jest timer odpytywania (domyślnie co **500 ms**, regulowany w zakresie `200–5000 ms`).
3. W każdym cyklu aplikacja wysyła **jedno zbiorcze zapytanie Modbus FC `0x03`** (Read Holding Registers) o rejestry **`HR 1..9`** — minimalizuje to ruch na magistrali RS-485 i opóźnienia na bramce TCP↔RS-485.
4. Jeśli podłączony sterownik ma starszy firmware (udostępniający tylko `HR 0..6`) i zwróci wyjątek Modbus `0x02` (*Illegal Data Address*), aplikacja automatycznie przełącza się na odczyt `HR 1..6` bez przerywania pracy.
5. Wszystkie operacje I/O są asynchroniczne i synchronizowane semaforem (`SemaphoreSlim`), więc interfejs nie zawiesza się podczas oczekiwania na odpowiedź ani przy rozłączaniu.

### Wysyłanie komend
- Komendy sterujące, pozycja docelowa i zmiana adresu wysyłane są funkcją Modbus **FC `0x06`** (*Write Single Register*).
- Natychmiast po wysłaniu komendy aplikacja wykonuje dodatkowy odczyt statusu, aby szybko odświeżyć stan na ekranie.

---

## 3. Mapa obsługiwanych rejestrów Modbus

| HR | Kierunek | Nazwa | Wartości / Opis |
|----|----------|-------|-----------------|
| `0` | Zapis | `COMMAND` | `0` = STOP, `2` = OPEN, `4` = CLOSE, `6` = CALIBRATE |
| `1` | Odczyt | `STATE` | `0` = STOP, `1` = OPENING, `2` = OPEN, `3` = CLOSING, `4` = CLOSED, `5` = CALIBRATING |
| `2` | Zapis | `TARGET_POS` | Pozycja docelowa `0–100%` |
| `3` | Odczyt | `CURRENT_POS` | Aktualna estymowana pozycja `0–100%` |
| `4` | Zapis / Odczyt | `ADDRESS` | Adres Modbus slave (`50–80`) |
| `5` | Odczyt | `UP_TIME` | Skalibrowany czas otwierania (jednostki `100 ms`, np. `182` = `18.2 s`) |
| `6` | Odczyt | `DOWN_TIME` | Skalibrowany czas zamykania (jednostki `100 ms`) |
| `7` | Odczyt | `ACS_UP_PP` | Peak-to-peak ADC czujnika ACS712 kanału UP (`0–4095`) |
| `8` | Odczyt | `ACS_DOWN_PP` | Peak-to-peak ADC czujnika ACS712 kanału DOWN (`0–4095`) |
| `9` | Odczyt | `ACS_STATUS` | Maska bitowa: `bit0` = ACS obecny, `bit1` = prąd płynie, `bit2` = grace, `bit3` = krańcówka |

---

## 4. Struktura projektu

```text
RollerShutter tester/
├── RollerShutter tester.sln        # Rozwiązanie Visual Studio 2022
├── RollerShutter tester.csproj     # Projekt .NET 8 (WinForms + System.IO.Ports)
├── Program.cs                      # Punkt wejścia aplikacji
├── Form1.cs                        # Logika UI, responsywny układ, obsługa komend i pollingu
├── Form1.Designer.cs               # Definicja kontrolek (kompatybilna z projektantem VS 2022)
├── Modbus/
│   ├── IModbusClient.cs            # Interfejs klienta, definicje rejestrów, model telemetrii, CRC-16
│   ├── ModbusRtuClient.cs          # Klient Modbus RTU dla portu COM (System.IO.Ports)
│   └── ModbusTcpClient.cs          # Klient Modbus TCP/IP (MBAP) oraz RTU over TCP
└── README.md                       # Ten dokument
```

---

## 5. Wymagania i uruchomienie

### Wymagania
- Windows 10 / 11
- **.NET 8.0 SDK** (lub Visual Studio 2022 z obciążeniem *Programowanie aplikacji klasycznych dla platformy .NET*)
- Pakiet NuGet: `System.IO.Ports` (wersja `8.0.0`, przywracany automatycznie)

### Uruchomienie w Visual Studio 2022
1. Otwórz plik `RollerShutter tester.sln`.
2. Zbuduj i uruchom projekt (**F5** lub **Ctrl+F5**).

### Budowanie z wiersza poleceń (CLI)
```powershell
dotnet build "RollerShutter tester.csproj"
dotnet run --project "RollerShutter tester.csproj"
```
