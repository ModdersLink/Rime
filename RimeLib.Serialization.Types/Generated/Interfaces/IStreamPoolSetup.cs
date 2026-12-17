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

/// <summary>StreamPoolSetup, in Havana, Warsaw.</summary>
public interface IStreamPoolSetup : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizeGen4a { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizeGen4b { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizeMobile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizePs3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizeWin32 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamBufferSizeXenon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountGen4a { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountGen4b { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountMobile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountPs3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountWin32 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamCountXenon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizeGen4a { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizeGen4b { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizeMobile { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizePs3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizeWin32 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StreamReadBlockSizeXenon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	StreamStarveMode StreamStarveMode { get; set; }
}
