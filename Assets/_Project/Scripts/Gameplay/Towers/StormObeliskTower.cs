namespace Aetherfall
{
    public sealed class StormObeliskTower : BaseTower
    {
        protected override void Attack()
        {
            var audio = AudioManager.Instance;
            Fire(audio != null ? audio.SFX_Atk_Storm : null);
        }
    }
}
