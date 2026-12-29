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
	/// BFUISoldierClassObjectEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUISoldierClassObjectEntityData :
		IEntityData
	{
		/// <remarks>
		/// StaticSoldierClass: 'BFUISoldierClassStruct' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { SoldierClassGuid: "00000000-0000-0000-0000-000000000000" } in Casablanca.<br/>
		/// </remarks>
		IBFUISoldierClassStruct StaticSoldierClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
