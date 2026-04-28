public class PickerHub : Hub
{
    private Crystal _targetCrystal;

    public void SetTargetCrystal(Crystal crystal)
    {
        _targetCrystal = crystal;
    }

    public Crystal GetTargetCrysta()
    {
        return _targetCrystal;
    }

    public void AddCrystal(Crystal crystal)
    {
        _crystals.Add(crystal);
    }
}