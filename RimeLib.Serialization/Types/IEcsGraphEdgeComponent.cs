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
	/// EcsGraphEdgeComponent, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsGraphEdgeComponent :
		IEcsComponent
	{
		/// <remarks>
		/// OriginNode: 'EcsEntityHandle' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { State: 0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IEcsEntityHandle OriginNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetNode: 'EcsEntityHandle' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { State: 0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IEcsEntityHandle TargetNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
