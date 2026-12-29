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
	/// CustomPathlinkDataMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICustomPathlinkDataMapping
	{
		/// <remarks>
		/// Behavior: 'PathlinkBehaviorComponent[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPathlinkBehaviorComponent?> Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsageMask: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint UsageMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomData: 'CustomPathLinkData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICustomPathLinkData? CustomData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
