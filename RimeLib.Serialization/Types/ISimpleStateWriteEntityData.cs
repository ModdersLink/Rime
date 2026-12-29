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
	/// SimpleStateWriteEntityData, declared in Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ISimpleStateWriteEntityData :
		ISimpleStateEntityData,
		ISimpleStateEntityBaseData
	{
		/// <remarks>
		/// Realm: 'Realm' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnPropertyChanged: 'Boolean' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		new bool TriggerOnPropertyChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
