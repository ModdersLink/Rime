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
	/// PersistentDataAsset, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IPersistentDataAsset :
		IAsset
	{
		/// <remarks>
		/// CategoryName: 'CString' in Genesis, Jupiter.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: "" in Genesis, Jupiter.<br/>
		/// </remarks>
		string CategoryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'PersistentDataProperty[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IPersistentDataProperty> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
