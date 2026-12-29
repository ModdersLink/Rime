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
	/// BTCheckNodeBase, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTCheckNodeBase :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// CheckContinuously: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CheckContinuously
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
