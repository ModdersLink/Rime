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
	/// ConcurrentNodeData, declared in FC25, FC26, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Kingston.<br/>
	/// </remarks>
	public interface IConcurrentNodeData :
		ICompositeNodeData
	{
		/// <remarks>
		/// ChildNodeStates: 'UInt64' in FC25, FC26, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Kingston.<br/>
		/// </remarks>
		ulong ChildNodeStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
