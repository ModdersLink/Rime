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
	/// ActionStateInterruptRule, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionStateInterruptRule
	{
		/// <summary>
		/// The type of ActionStateInterruptRule.ChampionTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIDTag?&gt;: 'IDTag[]' from Beyond, Glacier.<br/>
		/// IList&lt;IActionStateIdTag?&gt;: 'ActionStateIdTag[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ChampionTagsUnion(IList<IIDTag?>, IList<IActionStateIdTag?>);

		/// <summary>
		/// The type of ActionStateInterruptRule.ChallengerTags, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIDTag?&gt;: 'IDTag[]' from Beyond, Glacier.<br/>
		/// IList&lt;IActionStateIdTag?&gt;: 'ActionStateIdTag[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ChallengerTagsUnion(IList<IIDTag?>, IList<IActionStateIdTag?>);

		/// <remarks>
		/// ChampionTags: 'IDTag[]' in Beyond, Glacier, 'ActionStateIdTag[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		ChampionTagsUnion ChampionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengerTags: 'IDTag[]' in Beyond, Glacier, 'ActionStateIdTag[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		ChallengerTagsUnion ChallengerTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'StateInterruptBumpMode' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		StateInterruptBumpMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78fc9d72: 'ActionStateIdTag[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IActionStateIdTag?> _field_0x78fc9d72
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdf82d978: 'ActionStateIdTag[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IActionStateIdTag?> _field_0xdf82d978
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
