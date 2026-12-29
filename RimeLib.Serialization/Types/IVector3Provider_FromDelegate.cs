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
	/// Vector3Provider_FromDelegate, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface IVector3Provider_FromDelegate :
		IVector3Provider
	{
		/// <summary>
		/// The type of Vector3Provider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xa9e9292b: '_type_0xa9e9292b' from Glacier.<br/>
		/// Vector3FromSchematics2Delegate: 'Vector3FromSchematics2Delegate' from Morrison.<br/>
		/// </remarks>
		public union DelegateUnion(_type_0xa9e9292b, Vector3FromSchematics2Delegate);

		/// <remarks>
		/// Delegate: '_type_0xa9e9292b' in Glacier, 'Vector3FromSchematics2Delegate' in Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
