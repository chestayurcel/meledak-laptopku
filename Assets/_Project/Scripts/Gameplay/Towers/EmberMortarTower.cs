namespace Aetherfall
{
    public sealed class EmberMortarTower : BaseTower
    {
        protected override void Attack()
        {
            var audio = AudioManager.Instance;
            Fire(audio != null ? audio.SFX_Atk_Ember : null, Stats.splashRadius);
        }
    }
}
