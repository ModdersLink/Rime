///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// WeatherSequencerControllerEntityData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeatherSequencerControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ShowGoToPackageSlotInputs: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint ShowGoToPackageSlotInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEventNameHashes: 'Int32[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> InputEventNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantGotoEventNameHashes: 'Int32[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> InstantGotoEventNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePackage: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string ForcePackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
