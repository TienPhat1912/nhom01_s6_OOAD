namespace AnTam;

public sealed class KetQua<T>
{
    private readonly T duLieu;

    private KetQua(T duLieu, string? lyDo)
    {
        this.duLieu = duLieu;
        LyDo = lyDo;
    }

    public bool ThanhCong => LyDo == null;
    public string? LyDo { get; }

    internal static KetQua<T> Dat(T duLieu) => new(duLieu, null);
    internal static KetQua<T> TuChoi(string lyDo) => new(default!, lyDo);

    internal static KetQua<T> ThucHien(Func<T> thaoTac)
    {
        try
        {
            return Dat(thaoTac());
        }
        catch (NghiepVuException ex)
        {
            return TuChoi(ex.Message);
        }
    }

    internal T LayGiaTri()
    {
        if (LyDo is string lyDo) throw new NghiepVuException(lyDo);
        return duLieu;
    }
}

public sealed record KetQuaKiemTra(string? LyDo = null)
{
    public bool Dat => LyDo == null;

    internal static KetQuaKiemTra KiemTra(Action kiemTra)
    {
        try
        {
            kiemTra();
            return new();
        }
        catch (NghiepVuException ex)
        {
            return new(ex.Message);
        }
    }

    internal void XacNhan()
    {
        if (LyDo is string lyDo) throw new NghiepVuException(lyDo);
    }
}
