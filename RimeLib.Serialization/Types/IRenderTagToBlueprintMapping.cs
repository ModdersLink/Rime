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
	/// RenderTagToBlueprintMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRenderTagToBlueprintMapping
	{
		/// <summary>
		/// The type of RenderTagToBlueprintMapping.RenderTag, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceUIWorldIconRenderTag?: 'DiceUIWorldIconRenderTag' from Glacier.<br/>
		/// uint: 'UInt32' from Kingston.<br/>
		/// </remarks>
		public union RenderTagUnion(IDiceUIWorldIconRenderTag?, uint);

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
		/// RenderTag: 'DiceUIWorldIconRenderTag' in Glacier, 'UInt32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		RenderTagUnion RenderTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
