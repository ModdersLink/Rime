///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>StreamPoolAsset, in Havana, Venice, Warsaw.</summary>
public interface IStreamPoolAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IStreamPoolSetup> Setups { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamBufferSizePs3 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamBufferSizeWin32 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamBufferSizeXenon { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamCountPs3 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamCountWin32 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamCountXenon { get; set; }
	uint StreamPoolId { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamReadBlockSizePs3 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamReadBlockSizeWin32 { get; set; }
	/// <summary>In Venice.</summary>
	uint StreamReadBlockSizeXenon { get; set; }
	/// <summary>In Venice.</summary>
	StreamStarveMode StreamStarveMode { get; set; }
}
