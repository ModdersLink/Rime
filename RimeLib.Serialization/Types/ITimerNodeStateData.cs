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
	/// TimerNodeStateData, declared in FC25, FC26, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Kingston.<br/>
	/// </remarks>
	public interface ITimerNodeStateData :
		INodeStateData
	{
		/// <remarks>
		/// StartRunTime: 'Float32' in FC25, FC26, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Blittable in FC26.<br/>
		/// Default: -1.0 in FC25, FC26, Kingston.<br/>
		/// </remarks>
		float StartRunTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
