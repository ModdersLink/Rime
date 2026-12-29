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
	/// CompositeNodeData, declared in FC25, FC26, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Kingston.<br/>
	/// </remarks>
	public interface ICompositeNodeData :
		INodeStateData
	{
		/// <remarks>
		/// ChildOrder: 'Int16[]' in FC25, FC26, Kingston.<br/>
		/// Flags: none in FC25, FC26, Kingston.<br/>
		/// </remarks>
		IList<short> ChildOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextChildToRun: 'Int16' in FC25, FC26, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26, Kingston.<br/>
		/// </remarks>
		short NextChildToRun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
