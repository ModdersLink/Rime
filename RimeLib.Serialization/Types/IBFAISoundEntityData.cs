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
	/// BFAISoundEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IBFAISoundEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// SoundParams: 'BFAISound' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { SoundType: 1, Radius: 20.0, Priority: 50, Volume: 50, MaxInvestigators: 1 } in Havana.<br/>
		/// </remarks>
		IBFAISound SoundParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendOnce: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool SendOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
