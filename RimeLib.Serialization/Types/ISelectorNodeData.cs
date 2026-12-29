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
	/// SelectorNodeData, declared in FC25, FC26, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Kingston.<br/>
	/// </remarks>
	public interface ISelectorNodeData :
		ICompositeNodeData
	{
		/// <remarks>
		/// IsComingFromDeferredAction: 'Boolean' in FC25, FC26, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26, Kingston.<br/>
		/// </remarks>
		bool IsComingFromDeferredAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
