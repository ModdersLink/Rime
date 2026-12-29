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
	/// DiceUIWorldIconAssetLookupEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconAssetLookupEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of DiceUIWorldIconAssetLookupEntityData.RenderTag, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceUIWorldIconRenderTag?: 'DiceUIWorldIconRenderTag' from Glacier.<br/>
		/// uint: 'UInt32' from Kingston.<br/>
		/// </remarks>
		public union RenderTagUnion(IDiceUIWorldIconRenderTag?, uint);

		/// <remarks>
		/// configEntry: 'DiceUIWorldIconConfigEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceUIWorldIconConfigEntry? configEntry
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

		/// <remarks>
		/// SvgIndex: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int SvgIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeIndex: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int ShapeIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconIdentifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint IconIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenZone: 'DiceUIWorldIconScreenZone' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		DiceUIWorldIconScreenZone ScreenZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
