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
	/// IdleCyclesNodeData, declared in FC25, FC26, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Kingston.<br/>
	/// </remarks>
	public interface IIdleCyclesNodeData :
		INodeStateData
	{
		/// <summary>
		/// The type of IdleCyclesNodeData.CurrentRunCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from FC25, FC26.<br/>
		/// uint: 'UInt32' from Kingston.<br/>
		/// </remarks>
		public union CurrentRunCountUnion(int, uint);

		/// <remarks>
		/// CurrentRunCount: 'Int32' in FC25, FC26, 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Kingston.<br/>
		/// </remarks>
		CurrentRunCountUnion CurrentRunCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
