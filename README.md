# Kalenteri

**Kalenteri** is a Windows desktop application built with C# and WPF that displays swimming pool and lane availability using public booking data from the City of Oulu's Timmi system.

The application was developed to make swimming pool availability easier to monitor and to support appointment planning.

---

## Table of contents

**English**
1. [Overview](#overview)
2. [Screenshots](#screenshots)
3. [Features](#features)
4. [Architecture](#architecture)
5. [Technologies](#technologies)
6. [Timmi integration](#timmi-integration)
7. [Project status](#project-status)

**Suomeksi**
1. [Yleiskuvaus](#yleiskuvaus)
2. [Kuvakaappaukset](#kuvakaappaukset)
3. [Ominaisuudet](#ominaisuudet)
4. [Arkkitehtuuri](#arkkitehtuuri)
5. [Teknologiat](#teknologiat)
6. [Timmi-integraatio](#timmi-integraatio)
7. [Projektin tila](#projektin-tila)

---

# English

## Overview

Kalenteri is a WPF desktop application for viewing swimming pool and lane availability at swimming halls in Oulu.

The application collects public booking information from the Timmi booking system and presents it in a weekly calendar. Its purpose is to make availability easier to review when planning swimming-related appointments.

Kalenteri is a read-only application. It does not create, edit, or cancel bookings.

## Screenshots

### Normal calendar view

![Normal calendar view](docs/images/normal-calendar-view.png)

### Fit calendar view

![Fit calendar view](docs/images/fit-calendar-view.png)

## Features

- View swimming pool and lane availability at Linnanmaa, Raatti, and Jatuli swimming halls.
- Browse availability one calendar week at a time.
- Switch between a standard weekly calendar and a view that fits the week on screen.
- Select which swimming halls, pools, and resources are visible.
- Highlight school group and water exercise reservations with distinct border colors.
- Refresh booking information manually.
- Cache loaded week data during the application session.
- Save display preferences locally between application launches.

### Fit view scaling

The fit view calculates a scale factor that allows the weekly calendar to fit within the available window area. It measures the calendar content and the visible viewport, then uses the smaller of the width-based and height-based scale factors so that neither dimension exceeds the available space. The automatically calculated scale is capped at the original size, while the user's additional zoom level is preserved separately.

The fit calculation is scheduled again when the view is loaded or its size or displayed content changes. This includes changes to the selected swimming halls and pools, so the calendar can adapt to the amount of information currently displayed.

### Calendar visualization

Each pool has its own color to make resources easier to distinguish. School group and water exercise reservations are highlighted with separate border colors, while other reservations use the standard appearance. Pool and lane availability is presented in a compact calendar format, including the number of available lanes where applicable.

## Architecture

The solution is divided into five projects, with responsibilities separated by application layer.

| Project | Responsibility |
|---|---|
| `Kalenteri.App` | WPF user interface, application startup, and presentation logic |
| `Kalenteri.Core` | Core domain models and enumerations |
| `Kalenteri.Application` | Application services, use cases, and reservation classification |
| `Kalenteri.Infrastructure` | Timmi data retrieval, integration, and mapping |
| `Kalenteri.Tests` | Automated tests |

This separation keeps the user interface, application logic, domain models, and external data integration independent of one another.

## Technologies

- C#
- .NET 10
- Windows Presentation Foundation (WPF)
- XAML
- `HttpClient` for HTTP communication
- `System.Text.Json` for JSON processing
- xUnit for automated tests

## Timmi integration

Kalenteri retrieves publicly available booking information from the City of Oulu's Timmi booking system.

The integration retrieves calendar data for the swimming pool resources used by the application and maps the returned information into the application's own domain models.

### Data retrieval

The Timmi integration uses the public web interface's calendar data requests. The requested resources and date ranges are split into smaller batches to stay within the limits of the Timmi service. In the current implementation, data for the week is requested in two-day date ranges, with the required pool resources included in each request batch.

The calendar data is updated before the corresponding reservation details are retrieved. The resulting data from the batches is then combined for mapping into the application's models.

To avoid unnecessary requests, the application does not continuously poll Timmi in the background. Data is retrieved when the application loads, when the displayed week changes, or when the user requests a manual refresh.

### Data mapping

Timmi's resource and reservation data is converted into the application's own domain models. The mapping associates reservations with the pool or lane resources displayed by Kalenteri, and translates Timmi closure information into the application's reservation model.

The mapping also accounts for reservations that apply to an entire pool rather than to an individual lane. These reservations are associated with the relevant lane resources so that whole-pool bookings are represented in the calendar alongside lane-specific bookings.

The integration is read-only. Kalenteri does not create, modify, or cancel bookings in Timmi or Vello.

Changes to the public Timmi service may require corresponding updates to the integration.

## Project status

Kalenteri is a working MVP developed for a practical use case. It is being tested in day-to-day use, and further improvements may be made based on user feedback.

---

# Suomeksi

## Yleiskuvaus

Kalenteri on C#- ja WPF-teknologioilla toteutettu Windows-työpöytäsovellus, joka näyttää Oulun uimahallien altaiden ja ratavuorojen varaustilannetta.

Sovellus hakee julkisia varaustietoja Oulun kaupungin Timmi-varausjärjestelmästä ja esittää ne viikkokalenterissa. Tavoitteena on helpottaa allastilanteen tarkastelua ja ajanvarausten suunnittelua.

Kalenteri on vain luku -periaatteella toimiva sovellus. Se ei luo, muokkaa eikä peruuta varauksia.

## Kuvakaappaukset

### Normaali kalenterinäkymä

![Normaali kalenterinäkymä](docs/images/normal-calendar-view.png)

### Koko viikon sovitettu näkymä

![Koko viikon sovitettu näkymä](docs/images/fit-calendar-view.png)

## Ominaisuudet

- Näyttää Linnanmaan, Raatin ja Jatulin uimahallien altaiden ja ratojen varaustilanteen.
- Mahdollistaa kalenterin tarkastelun viikko kerrallaan.
- Sisältää normaalin viikkokalenterin sekä koko viikon näytölle sovittavan näkymän.
- Mahdollistaa näytettävien uimahallien, altaiden ja resurssien valitsemisen.
- Korostaa kouluryhmät ja vesivoimistelut omilla reunusväreillään.
- Mahdollistaa varaustietojen manuaalisen päivittämisen.
- Välimuistittaa ladatut viikkotiedot sovelluksen käyttöistunnon ajaksi.
- Tallentaa näyttöasetukset paikallisesti sovelluksen käynnistysten välillä.

### Fit-näkymän skaalaus

Koko viikon sovitettu näkymä laskee skaalauskertoimen, jolla viikkokalenteri saadaan mahtumaan käytettävissä olevaan ikkunatilaan. Sovellus mittaa kalenterin sisällön ja näkyvissä olevan alueen koon ja laskee niiden perusteella leveyden ja korkeuden sallimat skaalauskertoimet. Näistä valitaan pienempi, jotta kalenteri mahtuu molempiin mittoihin. Automaattinen skaalaus ei ylitä alkuperäistä kokoa, ja käyttäjän erikseen tekemä zoomaus säilytetään omana kertoimenaan.

Sovitus lasketaan uudelleen, kun näkymä latautuu tai sen koko tai näytettävä sisältö muuttuu. Tämä koskee myös uimahallien ja altaiden valintojen muutoksia, jolloin kalenteri mukautuu kulloinkin näytettävään tietomäärään.

### Kalenterin visualisointi

Jokaisella altaalla on oma värinsä, jotta eri resurssit on helpompi erottaa toisistaan. Kouluryhmien ja vesivoimistelujen varaukset korostetaan omilla reunusväreillään, kun taas muut varaukset käyttävät normaalia ulkoasua. Altaiden ja ratojen varaustilanne esitetään tiiviissä kalenterimuodossa, ja ratavarauksissa voidaan näyttää vapaiden ratojen määrä.

## Arkkitehtuuri

Ratkaisu on jaettu viiteen projektiin, joiden vastuut on eroteltu sovelluksen eri kerrosten mukaan.

| Projekti | Vastuu |
|---|---|
| `Kalenteri.App` | WPF-käyttöliittymä, sovelluksen käynnistys ja esityskerros |
| `Kalenteri.Core` | Keskeiset toimialuemallit ja enumeraatiot |
| `Kalenteri.Application` | Sovelluspalvelut, käyttötapaukset ja varausten luokittelu |
| `Kalenteri.Infrastructure` | Timmi-tietojen haku, integraatio ja tietojen muunnos |
| `Kalenteri.Tests` | Automaattiset testit |

Rakenne pitää käyttöliittymän, sovelluslogiikan, toimialuemallit ja ulkoiset integraatiot erillään toisistaan.

## Teknologiat

- C#
- .NET 10
- Windows Presentation Foundation (WPF)
- XAML
- `HttpClient` HTTP-yhteyksiin
- `System.Text.Json` JSON-tietojen käsittelyyn
- xUnit automaattisiin testeihin

## Timmi-integraatio

Kalenteri hakee julkisesti saatavilla olevia varaustietoja Oulun kaupungin Timmi-varausjärjestelmästä.

Integraatio hakee sovelluksen käyttämiin allasresursseihin liittyvät kalenteritiedot ja muuntaa palautetut tiedot sovelluksen omiksi toimialuemalleiksi.

### Tietojen hakeminen

Timmi-integraatio käyttää julkisen verkkopalvelun kalenteritietojen hakupyyntöjä. Haettavat resurssit ja päivämäärävälit jaetaan pienempiin osiin, jotta Timmin palvelun asettamat rajat eivät ylity. Nykyisessä toteutuksessa viikon tiedot haetaan kahden päivän jaksoissa siten, että kussakin pyynnössä ovat mukana tarvittavat allasresurssit.

Kalenteritiedot päivitetään ennen kyseisen jakson varaustietojen hakemista. Eri hakujaksoista saadut tiedot yhdistetään tämän jälkeen sovelluksen tietomalleihin muuntamista varten.

Tarpeettomien pyyntöjen välttämiseksi sovellus ei kysele Timmin tietoja jatkuvasti taustalla. Tiedot haetaan sovelluksen käynnistyessä, näytettävää kalenteriviikkoa vaihdettaessa tai käyttäjän käynnistäessä manuaalisen päivityksen.

### Tietojen muuntaminen

Timmin resurssi- ja varaustiedot muunnetaan sovelluksen omiksi toimialuemalleiksi. Muunnos yhdistää varaukset Kalenterissa näytettäviin allas- ja ratavarauksiin sekä muuntaa Timmin sulkemistiedot sovelluksen käyttämään varausmalliin.

Muunnoksessa huomioidaan myös koko allasta koskevat varaukset, jotka eivät kohdistu yksittäiseen rataan. Tällaiset varaukset yhdistetään altaan ratavarauksiin, jotta koko allasta koskevat varaukset näkyvät kalenterissa ratakohtaisten varausten rinnalla.

Integraatio toimii vain luku -periaatteella. Kalenteri ei luo, muokkaa eikä peruuta varauksia Timmissä tai Vellossa.

Timmin julkisen palvelun muutokset saattavat edellyttää muutoksia integraation toteutukseen.

## Projektin tila

Kalenteri on toimiva MVP, joka on kehitetty käytännön tarpeeseen. Sovellusta testataan normaalissa käytössä, ja sitä voidaan kehittää edelleen käyttäjäpalautteen perusteella.
