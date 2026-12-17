
# MeasurementServices.Api

Ett klimatmätningssystem som samlar in, hanterar och presenterar mätvärden från sensorer. Systemet består av ett backend-API och en webbsida där de senaste mätvärdena visas i separata rutor och uppdateras automatiskt var 10:e sekund.

## Vad programmet gör:

Systemet hanterar följande mätområden:

- **Inomhustemperatur** (°C)
- **Utomhustemperatur** (°C)
- **Luftfuktighet inomhus** (%)
- **Lufttryck utomhus** (hPa)

### Funktioner:

- Tar emot mätvärden från sensorer.
- Kontrollerar att inkommande mätdata är giltig.
- Sparar och hämtar mätvärden.
- Visar de senaste mätningarna på en webbsida.
- Uppdaterar värden automatiskt var 10:e sekund.
- Visar "Ingen data" om mätvärden saknas eller servern inte svarar.

---

## Projektstruktur:

Projektet är uppdelat i olika delar med tydliga ansvarsområden:

```text
MeasurementServices.Api/
├── Modules/
│   ├── Endpoints/
│   ├── Models/
│   ├── Repository/
│   └── Services/
├── wwwroot/
└── Program.cs
```

- **Endpoints:** Tar emot och hanterar API-anrop.
- **Models:** Beskriver hur mätvärden är uppbyggda.
- **Repository:** Ansvarar för att spara och hämta mätvärden.
- **Services:** Hanterar logik och validering.
- **wwwroot:** Innehåller webbsidans HTML, CSS och JavaScript.
- **Program.cs:** Konfigurerar och startar applikationen.

---

## API-endpoints

### Hämta mätvärden

| Metod | Endpoint | Funktion |
|---|---|---|
| GET | `/api/measurements/inside/temperature` | Hämtar senaste inomhustemperaturen |
| GET | `/api/measurements/outside/temperature` | Hämtar senaste utomhustemperaturen |
| GET | `/api/measurements/inside/humidity` | Hämtar senaste luftfuktigheten inomhus |

### Ta emot luftfuktighetsmätningar

| Metod | Endpoint | Funktion |
|---|---|---|
| POST | `/api/measurements/inside/humidity` | Tar emot en ny luftfuktighetsmätning |

---

## InsideHumidity – luftfuktighet inomhus

InsideHumidity är modulen som hanterar luftfuktighetsmätningar från inomhussensorer.

Modulen består av fyra delar:

- **Model:** Beskriver mätningens struktur, exempelvis sensor-ID, typ, plats, värde, enhet och tidsstämpel.
- **Endpoint:** Tar emot nya mätningar via POST och gör den senaste mätningen tillgänglig via GET.
- **Service:** Hanterar logik och validerar inkommande mätningar.
- **Repository:** Sparar och hämtar mätningar i minnet.

### Validering

Innan en mätning sparas kontrolleras bland annat att:

- Sensor-ID inte är tomt.
- Mätvärdet är numeriskt och giltigt.
- Luftfuktigheten ligger mellan 0 och 100 procent.
- Enheten är `%`.
- Typen är `humidity`.
- Platsen är `inside`.
- Tidsstämpeln är giltig.

Ogiltiga mätningar avvisas och sparas inte.

### Exempel på mätdata

```json
{
  "deviceId": "sensor-01",
  "type": "humidity",
  "location": "inside",
  "value": 45.9,
  "unit": "%",
  "timestamp": "2026-12-17T10:00:00+01:00"
}
```

### Testning

InsideHumidity har verifierats genom manuella tester med POST- och GET-anrop.

| Testfall | Testdata | Resultat |
|---|---|---|
| IH-01 – Giltigt värde | 45,9 % | Godkänt – mätningen sparades och kunde hämtas. |
| IH-02 – Ogiltigt värde | 120 % | Godkänt – mätningen avvisades med 400 Bad Request. |

Testfallen finns dokumenterade i `docs/testfall-insidehumidity.md`.

---

## Dataflöde

Systemet tar emot mätningar från sensorer via MQTT och en relay-applikation. Backend-API:et hanterar mätvärdena och gör dem tillgängliga för webbsidan.

Webbsidan hämtar de senaste värdena och uppdaterar presentationen automatiskt var 10:e sekund.

---

## Så startar du projektet

### Du behöver

- [.NET SDK](https://dotnet.microsoft.com/download)
- Visual Studio eller Visual Studio Code

### Starta applikationen

1. Öppna `MeasurementServices.Api` i Visual Studio.
2. Starta applikationen med **F5** eller genom att klicka på **Start**.
3. Öppna webbläsaren på `https://localhost:7009`.
4. Mätvärdena visas på webbsidan och uppdateras automatiskt.

Den lokala adressen kan variera beroende på projektets startinställningar.

---

## AI-användning

AI-verktyg har använts som stöd under utvecklingsarbetet, bland annat för att förstå tekniska begrepp, diskutera lösningar och felsöka.

Förslag har granskats och testats under arbetets gång. Gruppmedlemmarna ansvarar själva för sin implementation och för att verifiera att lösningen fungerar.
