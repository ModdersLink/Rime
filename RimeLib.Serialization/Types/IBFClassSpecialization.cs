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
	/// BFClassSpecialization, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFClassSpecialization :
		IUnlockAssetBase
	{
		/// <remarks>
		/// FieldSpecUnlocks: 'UnlockAssetBase[]' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> FieldSpecUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldSpecUnlocksLevels: 'UInt32[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<uint> FieldSpecUnlocksLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldSpecMaxActiveCount: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 3 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint FieldSpecMaxActiveCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
