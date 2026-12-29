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
	/// CharacterStatePhaseControllerData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStatePhaseControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStatePhaseControllerData.PhaseChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PhaseChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStatePhaseControllerData.TimeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union TimeChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStatePhaseControllerData.PhaseCalculationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PhaseCalculationChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// AntController: 'AntRef' in Casablanca, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PhaseChannelUnion PhaseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		TimeChannelUnion TimeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseCalculationChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PhaseCalculationChannelUnion PhaseCalculationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseCalculationMinBound: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float PhaseCalculationMinBound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseCalculationMaxBound: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float PhaseCalculationMaxBound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
