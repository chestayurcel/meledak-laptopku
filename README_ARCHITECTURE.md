# Aetherfall

Kelompok **Meledak Laptopku** beranggotakan satu orang. Kode sumber Aetherfall tersedia di [chestayurcel/meledak-laptopku](https://github.com/chestayurcel/meledak-laptopku).

**Tujuan pemain** adalah mempertahankan Aether Nexus dengan 20 HP hingga semua gelombang selesai. Tantangannya adalah membagi Mana antara membangun menara, meningkatkan level, dan menempatkan dua elemen agar mengenai musuh yang sama. Musuh yang lolos mengurangi HP sesuai jenisnya. Nexus yang mencapai 0 HP mengakhiri permainan.

[Pemetaan materi UCP 3](#pemetaan-materi-ucp-3) · [Enam pola arsitektur](#enam-pola-arsitektur) · [Reaksi elemen](#reaksi-elemen) · [Pemeriksaan Inspector](#pemeriksaan-inspector)

| Stage | Gelombang | Mana awal | Titik bangun | Panjang jalur | Kemunculan Abyssal Archon |
|---|---:|---:|---:|---:|---|
| Outer Courtyard | 5 | 200 | 8 | 32 unit | Gelombang 5, 4.400 HP |
| Inner Sanctum | 5 | 240 | 7 | 36 unit | Gelombang 5, 5.600 HP |
| Abyssal Core | 7 | 280 | 9 | 44 unit | Gelombang 4, 6.000 HP dan gelombang 7, 9.200 HP |

**Mulai lebih awal hanya memotong jeda.** Bonus 15 Mana telah dihapus. [WaveSpawner.StartWaveEarly](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L75) mengubah sisa waktu menjadi nol dan memberi tahu HUD. [RunWaves](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L83) tetap membayarkan `manaBonus` setelah gelombang bersih. Jika enam Sentinel pertama mati dan tidak ada transaksi lain, contoh di atas berakhir dengan **30 + 6 × 12 + 30 = 132 Mana** dan **150 skor**.

### Keseimbangan antarstage

Stage 1 mengenalkan kombinasi elemen. Di Stage 2, 240 Mana cukup untuk dua elemen berbeda. Stage 3 memberi tepat 280 Mana untuk membangun Frost, Ember dan Storm level 1. Menjelang akhir, sisakan titik tembak untuk menghadang Wisp yang melewati barisan depan dan bos yang mendekati Nexus.

| Stage | Mana per Wisp / Sentinel / Golem | HP reguler per gelombang, dalam persen dari HP dasar stage | Kecepatan gerak, dalam persen dari kecepatan dasar |
|---|---|---|---|
| 1 | 8 / 12 / 30 | 100, 100, 100, 170, 205 | 100 di semua gelombang |
| 2 | 7 / 10 / 25 | 100, 120, 145, 180, 215 | 100 di semua gelombang |
| 3 | 5 / 8 / 18 | 100, 130, 165, 200, 270, 330, 390 | 100, 100, 100, 105, 115, 125, 130 |

[Enemy.Configure](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L42) menghitung HP dan kecepatan saat musuh muncul. Pengali di [WaveDataSO](Assets/_Project/Scripts/Data/WaveDataSO.cs) selalu mengacu pada nilai dasar, sehingga HP Sentinel pada gelombang terakhir Stage 3 adalah 200 × 390% = 780. Pengali ini juga berlaku bagi Wisp panggilan. Wisp panggilan tetap memberi 0 Mana. Bos menggunakan konfigurasi sendiri dan memberi 150 Mana saat dikalahkan.

Di Stage 1, tiga gelombang pertama memberi waktu untuk belajar membangun dan meningkatkan menara. Pada [gelombang 4](Assets/_Project/Data/Waves/Stage01_Wave04.asset), 19 musuh muncul dengan jeda 0,85 detik. Pada [gelombang 5](Assets/_Project/Data/Waves/Stage01_Wave05.asset), jeda antara 14 musuh reguler turun menjadi 0,75 detik. Setelah musuh terakhir muncul, pemain mendapat peringatan selama 2,5 detik sebelum Abyssal Archon memasuki jalur. Bos yang lolos mengurangi 5 dari 20 HP Nexus.

Mulai gelombang 4 di Stage 1 dan 2 serta gelombang 5 di Stage 3, musuh datang dalam enam kelompok berurutan. Golem muncul lebih dulu, diikuti Sentinel, Wisp, Sentinel, Golem dan Wisp. Pada gelombang terakhir Stage 3, musuh reguler muncul setiap 0,55 detik. Jumlah musuh, bonus akhir gelombang, biaya menara, reaksi dan syarat bintang tetap sama.

## Pemetaan materi UCP 3

Panduan UCP 3 mengizinkan kelompok memilih salah satu dari **d** dan **e**. Proyek ini memilih **d**. Trigger dan collider tetap dipakai untuk poin **b**. Tautan di bawah menuju implementasi yang dapat dibuka saat interview.

| Poin | Implementasi | Bukti yang bisa ditunjukkan |
|---|---|---|
| a. Player input | [BuildNode.LateUpdate dan SelectAt](Assets/_Project/Scripts/Gameplay/BuildNode.cs#L69) membaca mouse dan keyboard dari Input System. `EventSystem` menyaring klik di atas UI sebelum raycast 3D. | Klik titik kosong, gunakan **1** Frost, **2** Ember atau **3** Storm. Klik tombol HUD dan periksa bahwa titik di baliknya tidak terpilih. |
| b. Trigger dan collider | [BaseTower.OnTriggerEnter dan OnTriggerExit](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L73) mengelola kandidat. [Nexus.OnTriggerEnter](Assets/_Project/Scripts/Gameplay/Nexus.cs#L22) memanggil `Enemy.ReachBase`. | Tunjukkan `BoxCollider` pada node dan `SphereCollider` di root musuh. Periksa `Is Trigger` serta `Rigidbody` kinematik pada menara dan Nexus. |
| c. Instantiate dan Destroy | [BuildNode.TryBuild dan TrySell](Assets/_Project/Scripts/Gameplay/BuildNode.cs#L158) membuat dan menjual menara. [WaveSpawner.Spawn](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L150) membuat musuh. [Enemy.Despawn](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L121) menjadwalkan penghapusan. | Amati Hierarchy saat menara dibuat, dijual, dan musuh mati. [FloatingText.FloatUp](Assets/_Project/Scripts/UI/FloatingText.cs#L24) juga menghapus teks setelah animasi. |
| d. Perpindahan dan perubahan **dipilih** | [Enemy.Update](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L67) dan [Projectile.Update](Assets/_Project/Scripts/Gameplay/Projectile.cs#L45) menggunakan `Vector3.MoveTowards`. `BaseTower.Update` memakai `Quaternion.Slerp` dan [ScaleVisual](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L59) mengubah skala. | Musuh berbelok di waypoint, turret mengikuti target, dan model membesar singkat saat dibangun atau ditingkatkan. |
| e. Physics **alternatif** | [BaseTower.Initialize](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L28) dan `Nexus.Awake` mengatur `isKinematic` dan mematikan gravitasi. `Physics.OverlapSphere` mencari sasaran area. | Gerakan lintasan diatur kode. Peran fisika di sini adalah mendeteksi interaksi dan mencari objek sekitar. |
| f. Audio | [AudioManager.Awake](Assets/_Project/Scripts/Core/AudioManager.cs#L30) membuat dua `AudioSource`. `OnSceneLoaded`, `SetBossMusic` dan `PlaySfx` mengatur pemutaran. [SettingsUI](Assets/_Project/Scripts/UI/SettingsUI.cs#L17) menghubungkan kontrol. | Turunkan **Effects** lalu klik **Back** untuk mendengar perubahan volume tombol. Musik tetap berjalan. Uji **Music** dan **Mute**, lalu dengarkan pergantian lagu saat bos muncul. |
| g. Coroutine | [WaveSpawner.Countdown](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L125), [ElementalHandler.Burn](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L169), [BossEnemy.ArcaneSurge](Assets/_Project/Scripts/Gameplay/Enemies/BossEnemy.cs#L24). | Jeda menghentikan waktu pertempuran. `AudioManager.SaveAfterDelay` memakai waktu nyata sehingga pengaturan tetap tersimpan saat jeda. |
| h. User Interface | [HUDManager.OnEnable dan OnDisable](Assets/_Project/Scripts/UI/HUDManager.cs#L27), [NodeUI.Refresh](Assets/_Project/Scripts/UI/NodeUI.cs#L79), [ResultUI.Show](Assets/_Project/Scripts/UI/ResultUI.cs#L34). | Tunjukkan saldo, tombol nonaktif saat Mana kurang, label MAX di level 3, dan panel hasil. |
| i. Scene flow | [SceneController.LoadStage dan Load](Assets/_Project/Scripts/Core/SceneController.cs#L32) memeriksa akses dan scene terdaftar. [EditorBuildSettings](ProjectSettings/EditorBuildSettings.asset) menyimpan urutannya. | `MainMenu → LevelSelect → Stage01/02/03`. Pause, Guide, Settings dan hasil adalah panel. Uji **Next Stage**, **Replay**, **Retry** dan kembali ke menu. |
| j. Data persistence | [SaveSystem](Assets/_Project/Scripts/Core/SaveSystem.cs#L19) membaca JSON, `RecordVictory` mencatat hasil, dan `Save` menulis berkas sementara sebelum mengganti berkas lama. | Menang, tutup aplikasi, buka lagi. Bintang, rekor, stage terbuka, volume, mute dan pilihan layar tetap tersedia. |

## Enam pola arsitektur

**Alur satu tembakan.** [GameManager.Start](Assets/_Project/Scripts/Core/GameManager.cs#L22) memasang pendengar sebelum memulai ekonomi dan gelombang. Ketika musuh masuk jangkauan, `BaseTower.PickTarget` mengutamakan indeks waypoint paling maju, lalu jarak tersisa terpendek ke waypoint berikutnya. `Attack → Fire → Projectile.Launch` mengirim peluru. Saat mengenai musuh, [Enemy.ReceiveHit](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L93) memproses elemen lalu damage dasar. Kematian menghasilkan event melalui `WaveSpawner.Resolve`. `GameManager.RewardKill` membayar Mana dan skor. Jalur musuh lolos memanggil `DamageNexus`.

| Pola | Cara kerja dan alasan teknis |
|---|---|
| 1. Component-Based Design | `Enemy.Initialize` mengambil [ElementalHandler](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L25) pada musuh yang sama. Tiap musuh punya aura, timer, dan cooldown sendiri. Pemisahan ini memungkinkan aturan reaksi berubah tanpa mengubah gerak di `Enemy.Update`. |
| 2. Inheritance dan polymorphism | [BaseTower.Fire](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L130) membagi alur peluncuran. [FrostSpireTower](Assets/_Project/Scripts/Gameplay/Towers/FrostSpireTower.cs), [EmberMortarTower](Assets/_Project/Scripts/Gameplay/Towers/EmberMortarTower.cs) dan [StormObeliskTower](Assets/_Project/Scripts/Gameplay/Towers/StormObeliskTower.cs) mengisi `Attack`. Ember meneruskan radius ledakan. `BossEnemy` mewarisi gerak dan HP dari `Enemy`, lalu mengkhususkan `Configure`, `OnSpawn` dan `OnSurvivedHit`. Ini menjaga satu aturan dasar untuk target dan kematian. |
| 3. ScriptableObject | [TowerDataSO.GetLevel](Assets/_Project/Scripts/Data/TowerDataSO.cs#L82) menyediakan statistik per level. [WaveDataSO](Assets/_Project/Scripts/Data/WaveDataSO.cs) menyimpan grup, interval, bonus dan bos. [ReactionConfigSO](Assets/_Project/Scripts/Data/ReactionConfigSO.cs) menyimpan parameter reaksi. Desainer bisa mengubah nilai bersama di Inspector. HP saat ini dan level tiap menara tetap milik objek yang bermain. |
| 4. Object pooling | [ObjectPool.Get dan Release](Assets/_Project/Scripts/Core/ObjectPool.cs#L19) memakai `Queue<GameObject>` untuk objek tersedia dan `HashSet<GameObject>` untuk objek yang sedang dipakai. Pool membuat peluru saat stok kosong. Setelah kembali, [Projectile.ResetForPool](Assets/_Project/Scripts/Gameplay/Projectile.cs#L84) membersihkan target, data dan daftar korban. Ini mengurangi pembuatan berulang dan mencegah peluru yang sama dipinjam dua kali. |
| 5. Observer Pattern | `EconomyManager.OnManaChanged` memicu pembaruan HUD dan pilihan node. `BuildNode.OnNodeSelected` dan `OnSelectionCleared` mengendalikan [NodeUI](Assets/_Project/Scripts/UI/NodeUI.cs#L39). [BossHealthBarUI](Assets/_Project/Scripts/UI/BossHealthBarUI.cs#L24) mengikuti event bos. UI berlangganan saat aktif dan melepasnya saat nonaktif. Logika permainan tetap bisa berjalan tanpa mencari label tiap frame. |
| 6. Serialisasi JSON | [SaveData dan StageSaveData](Assets/_Project/Scripts/Data/StageSaveData.cs) menyimpan nilai sederhana yang bisa diproses `JsonUtility`. [SaveSystem.RecordVictory](Assets/_Project/Scripts/Core/SaveSystem.cs#L48) mengambil nilai maksimum skor dan bintang secara terpisah. Skor tinggi dan bintang terbaik dapat berasal dari sesi berbeda. Berkas dapat dibaca untuk diagnosis, tetapi pemain juga dapat mengeditnya. |

[GameManager.Finish](Assets/_Project/Scripts/Core/GameManager.cs#L73) memeriksa `IsFinished`, mengembalikan waktu ke 1×, menghentikan spawner, mencatat kemenangan dan mengirim `OnGameEnded`. **20 HP memberi 3 bintang, 11–19 memberi 2, 1–10 memberi 1, dan 0 berarti kalah.** Kekalahan tidak menimpa rekor. Stage ketiga menyembunyikan **Next Stage**.

## Reaksi elemen

**Yang simetris adalah jenis reaksi.** [ElementalHandler.ApplyHit](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L31) memeriksa elemen yang tidak ada dalam pasangan. Ketika dua elemen berbeda sudah diketahui, ketiadaan Storm berarti Frost dan Ember. Ketiadaan Ember berarti Frost dan Storm. Kombinasi tersisa adalah Ember dan Storm. Cara ini berlaku untuk tepat tiga elemen.

1. Serangan pertama menempelkan aura selama **4 detik**. Serangan sejenis memperbarui timer. Aura yang habis kembali ke `None`.
2. Serangan berbeda saat aura masih aktif mengunci nomor frame, memulai cooldown **1,2 detik per musuh**, lalu mengosongkan aura sebelum menjalankan reaksi. Selama kunci aktif, damage dasar serta efek dasar Frost atau Ember tetap diproses, tetapi aura baru tidak terpasang.
3. [ReactionConfig](Assets/_Project/Data/Reactions/ReactionConfig.asset) menentukan damage reaksi dari level **serangan kedua**. Contoh pada target yang cukup kuat, Frost Lv.1 disusul Ember Lv.3 menghasilkan tambahan **210**. Urutan sebaliknya menghasilkan **75**. Keduanya tetap Thermal Shatter. Angka ini belum termasuk damage dasar dan Burn.

| Pasangan dalam urutan mana pun | Hasil pada level pemicu 1 / 2 / 3 | Rincian implementasi |
|---|---|---|
| Frost + Ember | **Thermal Shatter** memberi 75 / 130 / 210 pada satu target. | `ClearChill` menghentikan perlambatan. Burn memiliki timer sendiri. Muncul `SHATTER!` dan partikel jika prefab tersedia. |
| Frost + Storm | **Superconduct** memberi 35 / 60 / 95 per sasaran. | [Superconduct](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L97) mencari tetangga terdekat dalam radius 3,2 dari korban terakhir. Batas 3 / 4 / 5 sasaran **termasuk korban pertama** ditentukan oleh level Storm, meski Storm datang lebih dahulu. |
| Ember + Storm | **Overload** memberi 30 / 55 / 90 per sasaran. | [Overload](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L135) berpusat pada korban awal, radius 2,6. Stun berlangsung 0,5 / 0,65 / 0,8 detik. Setiap korban dihitung sekali. |

**Contoh untuk bos.** [BossEnemy](Assets/_Project/Scripts/Gameplay/Enemies/BossEnemy.cs#L8) mengalikan kekuatan slow dan durasi stun dengan 0,5. Frost Lv.3 memperlambat bos 22,5% dan Overload Lv.3 memberi stun 0,4 detik. `ArcaneSurge` membersihkan efek dan menaikkan kecepatan menjadi 1,5× selama 2,5 detik. [ClearEffects](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L224) mempertahankan cooldown reaksi selama pemilik masih hidup.

Jika bos **masih hidup dan HP turun di bawah 50%**, `OnSurvivedHit` memanggil Wisp satu kali. Jumlahnya 3, 4, 4, dan 5 sesuai urutan kemunculan bos. [Enemy.Initialize](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L29) membuat hadiah Mana panggilan menjadi 0. Skor Wisp tetap berlaku. `WaveSpawner` menunggu semua panggilan selesai meski bos sudah mati.

## Pemeriksaan Inspector

### Memeriksa hubungan objek

Gunakan [Stage01](Assets/_Project/Scenes/Stage01.unity) sebagai contoh. [Wizard](Assets/_Project/Scripts/Editor/AetherfallSetupWizard.cs#L70) membuat aset yang belum ada dan melewati scene yang sudah tersimpan. Menjalankan **Tools → Aetherfall → Setup Prototype** lagi tidak otomatis memperbaiki referensi yang dilepas pada scene lama.

| Objek | Periksa di Inspector | Gejala jika keliru |
|---|---|---|
| `Stage Systems` | `GameManager` merujuk ke `EconomyManager`, `Nexus` dan `WaveSpawner`. Nomor stage sesuai scene. `ObjectPool.prefab` menunjuk [Projectile](Assets/_Project/Prefabs/Projectiles/Projectile.prefab). | Saldo awal salah, stage gagal mulai, atau peluru gagal dibuat. |
| `Route` dan `WaveSpawner` | `WaypointPath.points` berurutan dari gerbang ke Nexus. Periksa [aset wave](Assets/_Project/Data/Waves), reaksi, Shatter, Lightning, serta prefab bos dan panggilan pada wave bos. | `WaveSpawner.ValidWave` menolak grup tidak valid. Posisi atau urutan titik salah mengubah jalur musuh. |
| `Build Nodes` | Pada **instance dalam scene**, sambungkan `game` dan `projectilePool`. Prefab node menyediakan tiga menara, `rangeIndicator` dan `BoxCollider`. Tiap menara memakai [data](Assets/_Project/Data/Towers) dengan elemen yang sesuai. | Klik, pilihan menara, atau transaksi gagal. Referensi ke sistem scene memang diisi pada instance. |
| `Canvas` dan `EventSystem` | Satu `InputSystemUIInputModule`, `GraphicRaycaster`, skala 1920 × 1080, kamera bertag `MainCamera`. Periksa `HUDManager.enemyUIPrefab`, `textPrefab`, `BossHealthBarUI.spawner`, panel hasil dan jeda. | Klik tidak diterima, bar hilang, atau panel tidak muncul kembali. Pengendali panel harus tetap aktif saat child disembunyikan. |

### Model 3D dan kredit

Sepuluh prefab memakai [koleksi mesh, material dan animasi Unity](Assets/_Project/Art/Models/Collection). Semua mesh berada di bawah `Visual`. Aset sudah dikonversi dari GLB sehingga proyek dapat dibuka tanpa memasang pengimpor glTF. [Shader Faceted](Assets/_Project/Art/Models/Collection/Faceted.shader) membaca warna vertex dan intensitas cahaya pada kanal alpha.

| Peran di Aetherfall | Model dan pembuat | Penyesuaian |
|---|---|---|
| Frost Spire | [Frost Tower](https://grab3d.com/models/buildings/frost-tower/) dari Grab3D | Kristal biru berputar bersama turret. |
| Ember Mortar | [Fire Brazier Tower](https://grab3d.com/models/buildings/fire-brazier-tower/) dari Grab3D | Mangkuk api dan bara oranye mengikuti arah bidikan. |
| Storm Obelisk dan proyektil | [Crystal Tower](https://grab3d.com/models/buildings/crystal-tower/) dari Grab3D | Bagian atas berwarna ungu. Kristal lepas `gem_floating` juga dipakai sebagai proyektil dengan warna sesuai elemen penembak. |
| Aether Nexus | [Defense Core Crystal](https://grab3d.com/models/props/defense-core-crystal/) dari Grab3D | Kristal utama dan kristal sudut menjadi cyan. Kristal utama melayang di atas alas. |
| Build Node | [Stone Tower Base](https://grab3d.com/models/buildings/tower-base-stone/) dari Grab3D | Fondasi kosong tersembunyi saat dibangun dan muncul kembali saat menara dijual. |
| Void Wisp | [Ghost Skull](https://poly.pizza/m/TX8r9WBXpe) oleh Quaternius | Warna ungu dan animasi terbang. |
| Corrupted Sentinel | [Skeleton](https://poly.pizza/m/yq5ATpujSt) oleh Quaternius | Kerangka bersenjata dengan animasi lari. |
| Obsidian Golem | [Furnace-Mouthed Lava Golem](https://polyfork.dev/asset/furnace-golem-base) oleh [Polyfork](https://polyfork.dev/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Bagian tubuh dan pakaian digabung. Skala, warna vertex, kerangka dan klip jalan disesuaikan untuk Unity. |
| Abyssal Archon | [Lich](https://grab3d.com/models/creatures/lich/) dari Grab3D | Mesh statis disederhanakan menjadi 20.739 segitiga. Gerak melayang dibuat di Unity. |

Model Grab3D dan Quaternius di atas berstatus [CC0](https://creativecommons.org/publicdomain/zero/1.0/). Lich berasal dari koleksi [High Detail Grab3D](https://grab3d.com/how-we-make-models/) yang menggunakan AI untuk membuat model dasar. Pertahankan kredit Polyfork, tautan lisensi dan keterangan perubahan saat membagikan aset Golem.

[EnemyMotion](Assets/_Project/Scripts/Gameplay/Enemies/EnemyMotion.cs) menyesuaikan kecepatan klip tiga musuh reguler dengan `Enemy.Speed`. Posisi musuh tetap mengikuti waypoint. Dasar menara diam ketika `Turret` berputar dan `Muzzle` tetap menjadi titik tembak. [BuildNode](Assets/_Project/Scripts/Gameplay/BuildNode.cs) menyembunyikan hanya child `Visual` fondasi sehingga pemain tetap bisa memilih menara.

### Lantai dan dekorasi arena

Ketiga arena memakai [mesh, tekstur dan material lokal](Assets/_Project/Art/Arena). Setiap scene menyimpan satu prefab dekorasi di bawah `Courtyard`. Untuk mengatur posisi satu objek, buka prefab stage terkait. Dekorasi hanya memiliki Transform, MeshFilter dan MeshRenderer sehingga tidak menambah collider pada titik bangun.

| Scene | Lantai | Prefab dan jumlah dekorasi |
|---|---|---|
| [Stage 1](Assets/_Project/Scenes/Stage01.unity) | [Rumput hijau](Assets/_Project/Art/Arena/Garden.png) dengan bunga kecil | [GardenDecor](Assets/_Project/Prefabs/Environment/GardenDecor.prefab) · 55 |
| [Stage 2](Assets/_Project/Scenes/Stage02.unity) | [Batu terakota](Assets/_Project/Art/Arena/Fortress.png) dengan retakan dan lumut | [FortressDecor](Assets/_Project/Prefabs/Environment/FortressDecor.prefab) · 43 |
| [Stage 3](Assets/_Project/Scenes/Stage03.unity) | [Batuan biru laut](Assets/_Project/Art/Arena/CrystalRuins.png) dengan guratan cyan | [CrystalRuinsDecor](Assets/_Project/Prefabs/Environment/CrystalRuinsDecor.prefab) · 23 |

Pola lantai dibuat secara prosedural lalu disimpan sebagai PNG 2048 × 1024. UV pada `FloorSlab` memetakan sumbu X dan Z ke tekstur. Garis tepi jalan mengikuti rute setiap stage pada tekstur masing-masing. Jika rute diubah, sesuaikan garis tersebut. Jalur krem memakai material Path yang sudah ada. Di Stage 3, satu ubin dekat Nexus diperpanjang untuk menutup celah antarsambungan.

Sembilan model dekorasi berasal dari Grab3D dengan lisensi [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Mesh disederhanakan dan warna permukaan dikonversi menjadi warna vertex untuk material AetherfallModels.

- Taman memakai [Grass Clump](https://grab3d.com/models/nature/grass-clump/), [Bush](https://grab3d.com/models/nature/bush/) dan [Rocky Outcrop](https://grab3d.com/models/nature/rocky-outcrop/).
- Benteng memakai [Ruin Archway](https://grab3d.com/models/buildings/ruin-archway/), [Broken Column Stump](https://grab3d.com/models/buildings/broken-column-stump/) dan [Ivy Covered Wall Ruin](https://grab3d.com/models/buildings/ivy-covered-wall-ruin/) bersama rumput dan bebatuan.
- Reruntuhan memakai [Dead Tree](https://grab3d.com/models/nature/dead-tree/), [Ruin Wall Segment](https://grab3d.com/models/buildings/ruin-wall-segment/) dan [Crystal Cluster](https://grab3d.com/models/nature/crystal-cluster/) bersama pilar patah.

### Mengganti model Visual

1. Impor model 3D ke [Art/Models](Assets/_Project/Art/Models). Untuk model buatan AI, ekspor ke FBX atau gunakan format yang sudah bisa diimpor proyek. Buka prefab terkait di [Prefabs](Assets/_Project/Prefabs) dalam Prefab Mode.
2. Pertahankan root, script, collider, `Rigidbody` dan child bernama persis `Visual`. Tempatkan model di bawah `Visual`. Lepas hanya mesh yang digantikan. Sesuaikan pivot, rotasi dan skala pada model. Arah depan mengikuti sumbu lokal +Z.
3. Pada menara, pertahankan child `Turret` dan `Muzzle` atau hubungkan kembali `BaseTower.turret` dan `muzzle`. Pada proyektil, `Projectile.Awake` mengambil renderer di bawah `Visual`. Periksa warna elemen setelah material diganti.
4. Simpan prefab dan uji di stage. Pastikan proyektil keluar dari ujung senjata, lingkaran tetap sesuai jangkauan, HP terlihat di atas musuh, dan animasi pembesaran tidak mengubah collider root.

### Musik latar dan kredit

Ketiga lagu berasal dari OpenGameArt. Para pembuatnya merilis lagu dengan [CC0 1.0](https://creativecommons.org/publicdomain/zero/), sehingga musik boleh diubah dan dibagikan bersama game maupun kode sumber. Berkas di [Audio/BGM](Assets/_Project/Audio/BGM) menggunakan WAV stereo 44,1 kHz. Volume disesuaikan dan ujung setiap klip diperhalus selama 2 milidetik untuk mengurangi bunyi klik saat mengulang. Unity memutar musik dengan Vorbis dalam mode **Streaming**.

| Slot | Judul dan sumber | Pembuat | Kapan diputar |
|---|---|---|---|
| `BGM_Menu` | [Once Upon a Time](https://opengameart.org/content/once-upon-a-time-loop) | TAD | Musik berlanjut dari MainMenu ke LevelSelect. |
| `BGM_Gameplay` | [Hope](https://opengameart.org/content/hopeorchestral-battle-music) | MintoDog | Saat masuk stage dan setelah bos dikalahkan atau mencapai Nexus. |
| `BGM_Boss` | [Determined Pursuit](https://opengameart.org/content/determined-pursuit-epic-orchestra-loop) | Emma_MA | Saat bos muncul di jalur. |

### Efek suara dan kredit

Folder [Audio/SFX](Assets/_Project/Audio/SFX) berisi 20 berkas WAV mono 44,1 kHz. Nama setiap berkas sesuai dengan slot di Inspector. Unity memuat klip pendek ini dalam format PCM. `PlaySfx` memanggil `PlayOneShot` agar suara tembakan, benturan dan reaksi bisa bertumpuk. Volume tembakan lebih rendah daripada peringatan bos karena beberapa menara bisa menembak sekaligus.

| Kelompok | Jumlah | Peristiwa |
|---|---:|---|
| Antarmuka | 3 | Klik, transaksi ditolak, gelombang dimulai |
| Menara | 3 | Bangun, tingkatkan, jual |
| Serangan | 3 | Frost, Ember, Storm |
| Reaksi | 3 | Shatter, Superconduct, Overload |
| Pertempuran | 2 | Musuh dikalahkan, Nexus terkena serangan |
| Bos | 4 | Peringatan, Arcane Surge, pemanggilan musuh, kematian bos |
| Hasil stage | 2 | Menang, kalah |

Sampel berikut tersedia dengan [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Sampel dipotong, diubah tinggi nadanya, dipadukan dan disesuaikan volumenya untuk Aetherfall.

- [Interface Sounds](https://opengameart.org/content/interface-sounds) oleh Kenney mencakup bunyi klik, kaca dan kesalahan.
- [80 CC0 RPG SFX](https://opengameart.org/content/80-cc0-rpg-sfx) oleh rubberduck menyediakan bunyi koin, batu, logam, api dan makhluk.
- [Freeze Spell](https://opengameart.org/content/freeze-spell-0) oleh artisticdude digunakan untuk Frost, Shatter dan kematian bos.
- [Electricity Game Sound Pack](https://opengameart.org/content/electricity-game-sound-pack) oleh faxcorp menyediakan percikan listrik, benturan perisai dan ledakan.
- [VSCO 2 Community Edition](https://versilian-studios.com/vsco-community/) oleh Versilian Studios menyediakan [sampel instrumen](https://github.com/sgossner/VSCO-2-CE/tree/440300901dfe9275fd84e0b7763af1f8443ae62e). Nada harpa, glockenspiel, trompet, horn dan perkusi dirangkai untuk memberi tanda saat gelombang dimulai, bos mendekat dan stage berakhir.

### Mengganti musik atau efek suara

1. Impor musik ke [Audio/BGM](Assets/_Project/Audio/BGM) dan efek ke [Audio/SFX](Assets/_Project/Audio/SFX). Gunakan klip yang boleh didistribusikan bersama game.
2. Buka **Assets → _Project → Prefabs → Environment → AudioManager** di luar Play Mode. Seret klip ke slot yang sesuai. Jika `BGM_Boss` dikosongkan, `SetBossMusic` memakai musik permainan. Simpan prefab agar semua scene memakai referensi yang sama.
3. Saat mengganti efek, jaga durasi tembakan tetap pendek. Peringatan bos berlangsung 2,5–3 detik. Klip kemenangan memberi jeda awal sekitar 0,23 detik agar kematian bos masih terdengar.
4. Jalankan dari MainMenu. Uji musik menu, musik saat bermain, efek tombol, tembakan dan reaksi. Turunkan **Music** dan **Effects** secara terpisah, aktifkan **Mute**, tutup lalu buka lagi game. `PlaySfx` melewati klip kosong sehingga Console yang bersih saja belum membuktikan suara terdengar. Buat ulang build setelah klip dipasang.
