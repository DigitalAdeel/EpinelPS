namespace EpinelPS.LobbyServer.Lostsector;

[GameRequest("/lostsector/savefieldobject")]
public class SaveFieldObject : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSaveLostSectorFieldObject req = await ReadData<ReqSaveLostSectorFieldObject>();
        User user = GetUser();

        ResSaveLostSectorFieldObject response = new();

        if (user.LostSectorData[req.SectorId].Objects.ContainsKey(req.Object.PositionId))
            user.LostSectorData[req.SectorId].Objects[req.Object.PositionId] = req.Object;
        else
            user.LostSectorData[req.SectorId].Objects.Add(req.Object.PositionId, req.Object);

        if (!string.IsNullOrEmpty(req.Object.PositionId) || req.Object.PositionId != "0")
        {
            user.LostSectorData[req.SectorId].TeamPositions.Clear();
            //user.LostSectorData[req.SectorId].TeamPositions.AddRange(req.Object.PositionId.ToList());
        }

        await WriteDataAsync(response);
    }
}
