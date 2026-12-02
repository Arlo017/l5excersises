# L5 – Paveldėjimas: gyvūnų registras

C# (.NET Framework 4.7.2) konsolinė programa. Tai 3 laboratorinio darbo šunų registras, praplėstas paveldėjimu: registruojami šunys, katės ir jūrų kiaulytės.

## Ką daro programa

1. Nuskaito visus gyvūnus iš vieno failo `Animals.csv`. Pirmas stulpelis nurodo tipą: `DOG`, `CAT` arba `GUINEAPIG`.
2. Atspausdina pradinį sąrašą, surikiuotą pagal vardą ir surikiuotą pagal gimimo datą.
3. Nuskaito skiepus iš `Vaccinations.csv` ir atnaujina paskutinio skiepo datas.
4. Atspausdina gyvūnus, kuriuos reikia skiepyti:
   - šunis – kartą per metus;
   - kates – kas 6 mėnesius;
   - jūrų kiaulytės neskiepijamos.
5. Atspausdina agresyvių šunų skaičių.
6. Paprašo įvesti veislę ir atspausdina tos veislės gyvūnus, kuriuos reikia skiepyti.

## Klasės

```
Animal (abstract)
├── Dog        + Aggresive, skiepai kas 1 metus
├── Cat        skiepai kas 6 mėnesius
└── GuineaPig  neskiepijama
```

| Failas | Paskirtis |
|---|---|
| `Animal.cs` | abstrakti bazinė klasė: ID, vardas, veislė, gimimo data, lytis, paskutinio skiepo data, amžius; abstrakti savybė `RequiresVaccination`; `Equals`, `GetHashCode`, `CompareTo` |
| `Dog.cs`, `Cat.cs`, `GuineaPig.cs` | išvestinės klasės, kiekviena savaip realizuoja `RequiresVaccination` |
| `Gender.cs` | lyties sąrašas |
| `AnimalsContainer.cs` | dinaminis masyvas gyvūnams; `sort(AnimalsComparator)` rikiuoja pagal pateiktą palygintoją |
| `AnimalsComparator.cs` | bazinis palygintojas (veislė, tada lytis) |
| `AnimalsComparatorByName.cs` | palygintojas pagal vardą, tada pagal ID |
| `AnimalsComporatorByBirthDate.cs` | palygintojas pagal gimimo datą, tada pagal ID |
| `Register.cs` | registras: filtrai, skiepų atnaujinimas, agresyvių šunų skaičiavimas |
| `Vaccination.cs` | skiepas: gyvūno ID ir data |
| `InOutUtils.cs` | failų skaitymas (`ReadAnimals` su `switch` pagal tipą) ir lentelės spausdinimas |
| `Program.cs` | `Main` |

## Savarankiškos užduotys

1. Spausdinimas rodo visas savybes, šunims ir agresyvumą (kitiems `-`).
2. Visų gyvūnų sąrašas spausdinamas du kartus: pagal vardą (tada ID) ir pagal gimimo datą (tada ID). Tam sukurti du palygintojai, paveldintys `AnimalsComparator`.
3. Pridėta `GuineaPig` klasė, kurios `RequiresVaccination` visada `false`.

## Duomenų failai

**`Animals.csv`**
```
DOG;123;Reksas;Buldogas;2014-01-01;Male;False
CAT;501;Murka;Persų;2019-05-10;Female
GUINEAPIG;601;Žiužis;Abisinė;2023-04-11;Male
```
Šunų eilutėje paskutinis stulpelis nurodo, ar šuo agresyvus (`True`/`False`).

**`Vaccinations.csv`** – `gyvūno ID;skiepo data`

## Kaip paleisti

1. Atidaryti `sav.l5.sln` su Visual Studio.
2. Paleisti (F5). Duomenų failai kompiliuojant automatiškai nukopijuojami į `bin\Debug`.
3. Paprašius įvesti veislę, pvz. `Taksas`.
