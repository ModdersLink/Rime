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
	/// DingoCharacterRecipeTemplateAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoCharacterRecipeTemplateAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DingoCharacterRecipeTemplateAsset.Tweakables, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x0044075a&gt;: '_type_0x0044075a[]' from Dingo.<br/>
		/// IList&lt;I_type_0x0afb6b88&gt;: '_type_0x0afb6b88[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TweakablesUnion(IList<I_type_0x0044075a>, IList<I_type_0x0afb6b88>);

		/// <summary>
		/// The type of DingoCharacterRecipeTemplateAsset.Slots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x2e1d8225&gt;: '_type_0x2e1d8225[]' from Dingo.<br/>
		/// IList&lt;I_type_0x36c3cbb6&gt;: '_type_0x36c3cbb6[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SlotsUnion(IList<I_type_0x2e1d8225>, IList<I_type_0x36c3cbb6>);

		/// <remarks>
		/// Tweakables: '_type_0x0044075a[]' in Dingo, '_type_0x0afb6b88[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		TweakablesUnion Tweakables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: '_type_0x2e1d8225[]' in Dingo, '_type_0x36c3cbb6[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SlotsUnion Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string TemplateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateKey: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int TemplateKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateVersion: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int TemplateVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
