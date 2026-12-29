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
	/// IntraSkipRequestEventData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IIntraSkipRequestEventData
	{
		/// <summary>
		/// The type of IntraSkipRequestEventData.IsReady, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Contact.<br/>
		/// float: 'Float32' from DAI.<br/>
		/// </remarks>
		public union IsReadyUnion(bool, float);

		/// <remarks>
		/// CurrentTime: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float CurrentTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntraSkipTime: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float IntraSkipTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReady: 'Boolean' in Contact, 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: true in Contact, 1.0 in DAI.<br/>
		/// </remarks>
		IsReadyUnion IsReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
