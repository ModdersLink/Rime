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
	/// TimesliceRodCreationEntityData, declared in Excalibur, Genesis, Glacier, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Glacier, Roboto.<br/>
	/// </remarks>
	public interface ITimesliceRodCreationEntityData :
		IEntityData
	{
		/// <remarks>
		/// ReferenceObjectDatas: 'ReferenceObjectData[]' in Excalibur, Genesis, Glacier, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Glacier, Roboto.<br/>
		/// </remarks>
		IList<IReferenceObjectData?> ReferenceObjectDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Excalibur, Genesis, Glacier, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto, 2 in Glacier.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
