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
	/// PersistenceCategorizationObject, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPersistenceCategorizationObject :
		IDataContainer
	{
		/// <remarks>
		/// CategorizationIndex: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int CategorizationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
