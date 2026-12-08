
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

namespace Com.IsartDigital.Rush
{
    public interface ISpawnable
    {
        uint StartTick { get; set; }
        uint TicksBetweenSpawn { get; set; }
        uint CubeSpawn { get; set; }
    }
}
