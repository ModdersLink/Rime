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
	/// DiceUIWorldIconMarkerEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconMarkerEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of DiceUIWorldIconMarkerEntityData.RenderTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIWorldIconRenderTag?&gt;: 'DiceUIWorldIconRenderTag[]' from Glacier.<br/>
		/// IList&lt;uint&gt;: 'UInt32[]' from Kingston.<br/>
		/// </remarks>
		public union RenderTagsUnion(IList<IDiceUIWorldIconRenderTag?>, IList<uint>);

		/// <remarks>
		/// WidgetBlueprint: 'RimeWidgetBlueprint' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? WidgetBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// Visible: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
