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
	/// FieldKitDropActionBaseData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IFieldKitDropActionBaseData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// FieldKitPrefabBlueprint: 'PrefabBlueprint' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IPrefabBlueprint? FieldKitPrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitTimeToLive: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 300.0 in Tunguska.<br/>
		/// </remarks>
		float KitTimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
