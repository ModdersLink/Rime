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
	/// CSMAnimationType, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ICSMAnimationType :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CSMAnimationType.StartBools, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAntRefBoolAssignment&gt;: 'AntRefBoolAssignment[]' from Beyond, Contact, Morrison.<br/>
		/// IList&lt;IAntRef&gt;: 'AntRef[]' from DAI.<br/>
		/// </remarks>
		public union StartBoolsUnion(IList<IAntRefBoolAssignment>, IList<IAntRef>);

		/// <summary>
		/// The type of CSMAnimationType.EndBools, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAntRefBoolAssignment&gt;: 'AntRefBoolAssignment[]' from Beyond, Contact, Morrison.<br/>
		/// IList&lt;IAntRef&gt;: 'AntRef[]' from DAI.<br/>
		/// </remarks>
		public union EndBoolsUnion(IList<IAntRefBoolAssignment>, IList<IAntRef>);

		/// <remarks>
		/// StartBools: 'AntRefBoolAssignment[]' in Beyond, Contact, Morrison, 'AntRef[]' in DAI.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		StartBoolsUnion StartBools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndBools: 'AntRefBoolAssignment[]' in Beyond, Contact, Morrison, 'AntRef[]' in DAI.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		EndBoolsUnion EndBools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerPointer: 'AntRef' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef ControllerPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootMotionType: 'RootMotionType' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		RootMotionType RootMotionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enumeration_TEMP: 'AntRef' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		IAntRef Enumeration_TEMP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
