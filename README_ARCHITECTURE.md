# Aetherfall

Nama Kelompok: **Meledak Laptopku**.

**Aetherfall** adalah game *tower defense* 3D untuk satu pemain. Tugasmu melindungi **Aether Nexus**, kristal berwarna sian di ujung jalur, dari serbuan pasukan Abyssal Archon. Nexus memiliki **20 HP** di awal setiap arena. Setiap musuh yang lolos mengurangi HP Nexus. Kamu menang jika Nexus masih memiliki setidaknya 1 HP saat gelombang terakhir berakhir.

Dari atas arena, kamu bisa melihat seluruh jalur dari gerbang musuh hingga Nexus. Musuh terus bergerak saat kamu memilih menara. Dengan **Mana** yang terbatas, kamu harus memutuskan kapan perlu memperkuat menara yang ada dan kapan perlu membangun pertahanan di ruas jalan yang masih terbuka.

Penempatan menara menentukan elemen mana yang bisa bereaksi. Di satu tikungan, Frost Spire bisa memperlambat musuh agar Ember Mortar sempat menghantamnya dan memicu **Thermal Shatter**. Jika kedua menara terlalu berjauhan, aura Frost bisa hilang sebelum serangan api tiba.

## Cara bermain

1. Pilih **Play** di menu utama, lalu pilih **Outer Courtyard** untuk memulai permainan.
2. Klik fondasi batu bertanda bintang emas dan pilih menara sesuai Mana yang tersedia. Menara otomatis menembak musuh terdepan dalam jangkauannya.
3. Gunakan hitung mundur **10 detik** sebelum setiap gelombang untuk menyiapkan pertahanan. Pilih **Start Wave Early** jika sudah siap. Tombol ini mempercepat awal gelombang tanpa memberi tambahan Mana.
4. Selama pertempuran, kamu bisa membangun menara, meningkatkan levelnya, atau menjualnya. Perhatikan lingkaran jangkauan saat memilih menara untuk melihat bagian jalur yang terlindungi.
5. Kalahkan musuh untuk memperoleh Mana dan skor. Kamu juga mendapat bonus Mana di akhir setiap gelombang, kecuali gelombang terakhir.

## Arena dan gelombang

Ada **17 gelombang** dalam tiga arena. Menang dengan minimal satu bintang membuka arena berikutnya.

| Arena | Gelombang | Mana awal | Titik bangun | Kemunculan Abyssal Archon |
|---|---:|---:|---:|---|
| Outer Courtyard | 5 | 200 | 8 | Gelombang 5 dengan 4.400 HP |
| Inner Sanctum | 5 | 240 | 7 | Gelombang 5 dengan 5.600 HP |
| Abyssal Core | 7 | 280 | 9 | Gelombang 4 dengan 6.000 HP dan gelombang 7 dengan 9.200 HP |

- **Outer Courtyard** berada di taman berumput. Dua fondasi di dekat belokan pertama cocok untuk memadukan Frost dan Ember sebelum Golem tiba.
- Di **Inner Sanctum**, jalur musuh melintasi benteng berlantai terakota. Hanya ada tujuh titik bangun. Pilih tikungan yang memungkinkan satu menara menjangkau dua ruas jalan sekaligus.
- **Abyssal Core** membentang di antara reruntuhan batu biru dan kristal sian. Mana awal cukup untuk membangun ketiga jenis menara. Musuh bergerak semakin cepat mulai gelombang keempat, jadi sisakan pertahanan di dekat Nexus.

## Menara dan Mana

Setiap menara memiliki tiga level. **Upgrade** memperkuat serangan, memperluas jangkauan, dan mempersingkat jeda antartembakan. **Sell** mengembalikan sebagian Mana dan mengosongkan fondasi. Panel menara menampilkan nilai jual sebelum kamu mengambil keputusan.

| Menara | Bangun | Ke level 2 | Ke level 3 | Kegunaan |
|---|---:|---:|---:|---|
| Frost Spire | 70 Mana | 85 Mana | 130 Mana | Memperlambat musuh sebesar 25%, 35%, atau 45% sesuai level. |
| Ember Mortar | 100 Mana | 120 Mana | 180 Mana | Menghantam beberapa musuh dalam satu ledakan dan membakar mereka selama 4–4,5 detik. |
| Storm Obelisk | 110 Mana | 135 Mana | 200 Mana | Memberi 40, 72, atau 125 poin kerusakan pada satu sasaran per tembakan. |

### Strategi awal di Outer Courtyard

Bangun Frost Spire dan Ember Mortar di dekat belokan pertama. Keduanya menghabiskan 170 dari 200 Mana awal. Jika kedua menara mengalahkan keenam Corrupted Sentinel, kamu mendapat 72 Mana dari musuh dan 30 Mana dari bonus gelombang. Saldo **132 Mana** cukup untuk meningkatkan salah satu menara atau membangun Storm Obelisk agar ketiga reaksi elemen bisa terjadi.

## Reaksi elemen

Serangan pertama meninggalkan aura selama **4 detik**. Serangan sejenis memulai ulang hitungan itu. Jika elemen lain mengenai musuh yang sama sebelum auranya hilang, kedua elemen memicu reaksi. Musuh tersebut baru bisa menerima reaksi berikutnya setelah **1,2 detik**.

| Kombinasi | Reaksi | Efek | Kerusakan per sasaran (Lv. 1 / 2 / 3) |
|---|---|---|---:|
| Frost + Ember | **Thermal Shatter** | Menghantam satu musuh dan mengakhiri efek perlambatan Frost. | 75 / 130 / 210 |
| Frost + Storm | **Superconduct** | Petir merambat ke musuh terdekat. Level Storm menentukan batas 3, 4, atau 5 sasaran, termasuk musuh pertama. | 35 / 60 / 95 |
| Ember + Storm | **Overload** | Ledakan melukai musuh di sekitar sasaran dan melumpuhkan mereka selama 0,5, 0,65, atau 0,8 detik. | 30 / 55 / 90 |

**Kerusakan reaksi mengikuti level menara pemicu**, yaitu menara yang serangannya tiba saat aura elemen lain masih aktif. Jika Frost level 1 mengenai musuh lebih dulu dan Ember level 3 menyusul, Thermal Shatter memberi 210 poin kerusakan tambahan. Dalam urutan sebaliknya, keduanya tetap memicu Thermal Shatter, dengan tambahan 75 poin.

## Musuh dan bos

Void Wisp bisa mendahului Obsidian Golem meskipun muncul belakangan. Padukan perlambatan Frost dengan serangan area Ember untuk menahan rombongan di satu tikungan, lalu tempatkan Storm di sepanjang jalur berikutnya untuk menghadapi musuh yang bertahan.

| Musuh | Ciri khas | Kerusakan pada Nexus | Skor | Mana di arena 1 / 2 / 3 |
|---|---|---:|---:|---:|
| Void Wisp | Paling cepat, tetapi memiliki HP paling rendah. | 1 | 15 | 8 / 7 / 5 |
| Corrupted Sentinel | Prajurit dengan kecepatan dan daya tahan sedang yang menyerbu dalam kelompok. | 1 | 25 | 12 / 10 / 7 |
| Obsidian Golem | Bergerak lambat dengan HP tertinggi di antara musuh biasa. | 2 | 75 | 30 / 25 / 18 |
| Abyssal Archon | Bos yang dapat mempercepat gerak dan memanggil Void Wisp. | 5 atau 8 | 500 | 150 / 150 / 150 |

### Abyssal Archon

Peringatan muncul sebelum bos memasuki jalur, lalu musik pertempuran berganti saat ia tiba. Jika lolos, Abyssal Archon mengurangi **5 HP** Nexus. Khusus pada gelombang terakhir Abyssal Core, kerusakannya mencapai **8 HP**.

- Bos hanya menerima separuh efek perlambatan Frost dan separuh durasi lumpuh dari Overload.
- **Arcane Surge** membersihkan efek elemen pada bos dan membuatnya bergerak 50% lebih cepat selama 2,5 detik.
- Jika bos masih hidup saat HP-nya turun di bawah 50%, ia memanggil tiga hingga lima Void Wisp sekali dalam pertempuran. Wisp panggilan memberi skor tanpa Mana. Gelombang tetap berlangsung selama masih ada musuh di jalur, termasuk setelah bos tumbang.

## Bintang dan progres

Sisa HP Aether Nexus menentukan jumlah bintang. Skor, waktu, dan sisa Mana tidak memengaruhi penilaian ini.

| Sisa HP | Hasil |
|---|---|
| 20 HP | 3 bintang |
| 11–19 HP | 2 bintang |
| 1–10 HP | 1 bintang |
| 0 HP | 0 bintang dan permainan berakhir dengan **Nexus Fallen** |

Saat **Stage Clear** muncul, pilih **Replay** untuk mengulang arena. Setelah memenangkan arena pertama atau kedua, kamu juga bisa langsung melanjutkan lewat **Next Stage**. Jika kalah, pilih **Retry** untuk mencoba lagi.

Kamu bisa mengumpulkan hingga **9 bintang**. Game menyimpan skor tertinggi dan perolehan bintang terbaik setiap arena secara terpisah. Kamu bisa mengejar skor baru tanpa kehilangan tiga bintang yang sudah diraih. Menu **Level Select** menampilkan kedua rekor tersebut.

## Kontrol dan pengaturan

| Kontrol | Fungsi |
|---|---|
| Klik kiri pada fondasi | Membuka pilihan menara. |
| **1** / **2** / **3** | Membangun Frost Spire (1), Ember Mortar (2), atau Storm Obelisk (3) pada fondasi kosong yang dipilih. |
| Klik kiri pada menara | Melihat jangkauan, statistik, biaya peningkatan, dan nilai jual. |
| **Spasi** | Beralih antara kecepatan 1× dan 2×. |
| **Esc** | Membatalkan pilihan. Jika tidak ada yang dipilih, menjeda atau melanjutkan permainan. |

Buka **Guide** dari menu utama atau saat jeda untuk melihat kombinasi elemen, kontrol, dan syarat bintang. Di **Settings**, kamu bisa mengatur volume musik dan efek suara secara terpisah, mematikan suara, serta memilih mode layar penuh. Game menyimpan pengaturan ini secara otomatis.

**Reset Progress** di pengaturan menu utama menghapus rekor skor dan bintang serta mengunci kembali arena kedua dan ketiga setelah kamu mengonfirmasi pilihan.

<details>
<summary><strong>Kredit model, musik, dan efek suara</strong></summary>

### Model 3D dan lingkungan

Model Grab3D dan Quaternius menggunakan lisensi [CC0](https://creativecommons.org/publicdomain/zero/1.0/). Model Lich berasal dari koleksi [High Detail Grab3D](https://grab3d.com/how-we-make-models/) yang menggunakan AI untuk membuat model dasar.

- **Grab3D** menyediakan [Frost Tower](https://grab3d.com/models/buildings/frost-tower/), [Fire Brazier Tower](https://grab3d.com/models/buildings/fire-brazier-tower/), [Crystal Tower](https://grab3d.com/models/buildings/crystal-tower/), [Defense Core Crystal](https://grab3d.com/models/props/defense-core-crystal/) dan [Stone Tower Base](https://grab3d.com/models/buildings/tower-base-stone/) untuk menara, Nexus, dan fondasi, serta [Lich](https://grab3d.com/models/creatures/lich/) untuk Abyssal Archon.
- **Quaternius** menyediakan [Ghost Skull](https://poly.pizza/m/TX8r9WBXpe) untuk Void Wisp dan [Skeleton](https://poly.pizza/m/yq5ATpujSt) untuk Corrupted Sentinel.
- **Obsidian Golem** menggunakan [Furnace-Mouthed Lava Golem](https://polyfork.dev/asset/furnace-golem-base) karya [Polyfork](https://polyfork.dev/) dengan lisensi [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Adaptasi Aetherfall mencakup penggabungan mesh tubuh dan pakaian serta penyesuaian skala, warna vertex, kerangka, dan animasi berjalan.
- **Dekorasi Grab3D** meliputi [Grass Clump](https://grab3d.com/models/nature/grass-clump/), [Bush](https://grab3d.com/models/nature/bush/), [Rocky Outcrop](https://grab3d.com/models/nature/rocky-outcrop/), [Ruin Archway](https://grab3d.com/models/buildings/ruin-archway/), [Broken Column Stump](https://grab3d.com/models/buildings/broken-column-stump/), [Ivy Covered Wall Ruin](https://grab3d.com/models/buildings/ivy-covered-wall-ruin/), [Dead Tree](https://grab3d.com/models/nature/dead-tree/), [Ruin Wall Segment](https://grab3d.com/models/buildings/ruin-wall-segment/) dan [Crystal Cluster](https://grab3d.com/models/nature/crystal-cluster/).

### Musik dan efek suara

Ketiga lagu latar tersedia di OpenGameArt dengan lisensi [CC0](https://creativecommons.org/publicdomain/zero/).

| Suasana | Musik | Pencipta |
|---|---|---|
| Menu utama dan pemilihan arena | [Once Upon a Time](https://opengameart.org/content/once-upon-a-time-loop) | TAD |
| Pertempuran | [Hope](https://opengameart.org/content/hopeorchestral-battle-music) | MintoDog |
| Pertarungan bos | [Determined Pursuit](https://opengameart.org/content/determined-pursuit-epic-orchestra-loop) | Emma_MA |

Dua puluh efek suara Aetherfall menggunakan sampel berlisensi [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) dari lima sumber.

- [Interface Sounds](https://opengameart.org/content/interface-sounds) oleh Kenney
- [80 CC0 RPG SFX](https://opengameart.org/content/80-cc0-rpg-sfx) oleh rubberduck
- [Freeze Spell](https://opengameart.org/content/freeze-spell-0) oleh artisticdude
- [Electricity Game Sound Pack](https://opengameart.org/content/electricity-game-sound-pack) oleh faxcorp
- [VSCO 2 Community Edition](https://versilian-studios.com/vsco-community/) oleh Versilian Studios, termasuk [sampel instrumen](https://github.com/sgossner/VSCO-2-CE/tree/440300901dfe9275fd84e0b7763af1f8443ae62e)

</details>
