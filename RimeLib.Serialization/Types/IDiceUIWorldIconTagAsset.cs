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
	/// DiceUIWorldIconTagAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconTagAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of DiceUIWorldIconTagAsset.RenderTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIWorldIconRenderTag?&gt;: 'DiceUIWorldIconRenderTag[]' from Glacier.<br/>
		/// IList&lt;string&gt;: 'CString[]' from Kingston.<br/>
		/// </remarks>
		public union RenderTagsUnion(IList<IDiceUIWorldIconRenderTag?>, IList<string>);

		/// <summary>
		/// The type of DiceUIWorldIconTagAsset.TypeTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIWorldIconTypeTag?&gt;: 'DiceUIWorldIconTypeTag[]' from Glacier.<br/>
		/// IList&lt;string&gt;: 'CString[]' from Kingston.<br/>
		/// </remarks>
		public union TypeTagsUnion(IList<IDiceUIWorldIconTypeTag?>, IList<string>);

		/// <remarks>
		/// RenderTags: 'DiceUIWorldIconRenderTag[]' in Glacier, 'CString[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		RenderTagsUnion RenderTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeTags: 'DiceUIWorldIconTypeTag[]' in Glacier, 'CString[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		TypeTagsUnion TypeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
