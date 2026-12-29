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
	/// StimCollection, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IStimCollection
	{
		/// <summary>
		/// The type of StimCollection.Stims, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x3de2810b&gt;: '_type_0x3de2810b[]' from Dingo.<br/>
		/// IList&lt;I_type_0x8dd8756d&gt;: '_type_0x8dd8756d[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union StimsUnion(IList<I_type_0x3de2810b>, IList<I_type_0x8dd8756d>);

		/// <remarks>
		/// _field_0x41499893: 'StimBroadcastCondition[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IStimBroadcastCondition> _field_0x41499893
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stims: '_type_0x3de2810b[]' in Dingo, '_type_0x8dd8756d[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		StimsUnion Stims
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1afe734a: 'StimBroadcastCondition[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IStimBroadcastCondition> _field_0x1afe734a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
