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
	/// BWCSMAction_InputRestriction, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 1 in Beyond, Morrison.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_InputRestriction :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_InputRestriction.DisabledInputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Beyond, Morrison.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from Contact, DAI.<br/>
		/// </remarks>
		public union DisabledInputsUnion(IList<EntryInputAction>, IList<int>);

		/// <remarks>
		/// DisabledInputs: 'EntryInputAction[]' in Beyond, Morrison, 'Int32[]' in Contact, DAI.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		DisabledInputsUnion DisabledInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReapplyEveryFrame: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ReapplyEveryFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
