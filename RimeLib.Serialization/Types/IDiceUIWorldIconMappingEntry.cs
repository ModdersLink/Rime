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
	/// DiceUIWorldIconMappingEntry, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconMappingEntry
	{
		/// <summary>
		/// The type of DiceUIWorldIconMappingEntry.RenderTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIWorldIconRenderTag?&gt;: 'DiceUIWorldIconRenderTag[]' from Glacier.<br/>
		/// IList&lt;uint&gt;: 'UInt32[]' from Kingston.<br/>
		/// </remarks>
		public union RenderTagsUnion(IList<IDiceUIWorldIconRenderTag?>, IList<uint>);

		/// <remarks>
		/// RenderTags: 'DiceUIWorldIconRenderTag[]' in Glacier, 'UInt32[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		RenderTagsUnion RenderTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SVGs: 'SvgImage[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISvgImage?> SVGs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shapes: 'RimeVectorShapeAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IRimeVectorShapeAsset?> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateWidgetSetting: 'DiceUIWorldIconRotateWidgetSetting' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		DiceUIWorldIconRotateWidgetSetting RotateWidgetSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zone: 'DiceUIWorldIconScreenZone' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		DiceUIWorldIconScreenZone Zone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
