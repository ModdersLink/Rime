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
	/// AttribDBBundle, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttribDBBundle :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AttribDBs: 'AttribDB[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAttribDB?> AttribDBs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SchemaHash: 'Guid' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26.<br/>
		/// </remarks>
		Guid SchemaHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
