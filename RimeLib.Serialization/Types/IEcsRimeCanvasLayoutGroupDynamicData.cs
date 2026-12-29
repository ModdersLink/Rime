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
	/// EcsRimeCanvasLayoutGroupDynamicData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsRimeCanvasLayoutGroupDynamicData
	{
		/// <remarks>
		/// Padding: 'RimeEdgeSizes' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Right: 0, top: 0, bottom: 0, Left: 0 } in Dingo, { Right: 0, Bottom: 0, Top: 0, Left: 0 } in Dingo_1.0.32.5, { Left: 0, Top: 0, Right: 0, Bottom: 0 } in FC25, FC26, Madden25, Madden26, { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Glacier.<br/>
		/// </remarks>
		IRimeEdgeSizes Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowDirection: 'RimeFlowDirection' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		RimeFlowDirection FlowDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
