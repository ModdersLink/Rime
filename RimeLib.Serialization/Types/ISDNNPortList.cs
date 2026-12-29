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
	/// SDNNPortList, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface ISDNNPortList :
		IAntAsset
	{
		/// <remarks>
		/// PortList: 'SDNNPort[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ISDNNPort?> PortList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopIndex: 'Int32[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<int> TopIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
