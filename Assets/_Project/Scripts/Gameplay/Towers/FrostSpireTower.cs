namespace Aetherfall
{
    public sealed class FrostSpireTower : BaseTower
    {
        protected override void Attack()
        {
            var audio = AudioManager.Instance;
            Fire(audio != null ? audio.SFX_Atk_Frost : null);
        }
    }
}
