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
	/// SDNNNodeReference, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ISDNNNodeReference :
		IAntAsset
	{
		/// <remarks>
		/// NodeName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string NodeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int LayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
