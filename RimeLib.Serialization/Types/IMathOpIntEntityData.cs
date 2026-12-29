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
	/// MathOpIntEntityData, declared in DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Talladega.<br/>
	/// </remarks>
	public interface IMathOpIntEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Talladega.<br/>
		/// Default: 0 in DAI, Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Operators: 'MathOpInt[]' in DAI, Talladega.<br/>
		/// Flags: none in DAI, Talladega.<br/>
		/// </remarks>
		IList<MathOpInt> Operators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
