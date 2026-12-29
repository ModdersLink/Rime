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
	/// IncomPilotCustomizationEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomPilotCustomizationEntityData :
		IIncomCustomizationBaseEntityData
	{
		/// <remarks>
		/// DefaultFullBodyParts: 'PilotConfigCollection' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IPilotConfigCollection? DefaultFullBodyParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBodyPartBaseConfig: 'BodyPartBaseConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IBodyPartBaseConfig? DefaultBodyPartBaseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyPartsToExclude: 'BodyPartIndex[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<BodyPartIndex> BodyPartsToExclude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesToRandomize: 'IncomCustomizationCategory[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IncomCustomizationCategory> CategoriesToRandomize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AcceptedRacesInFirstBootFlow: 'VisualUnlockRace[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<VisualUnlockRace> AcceptedRacesInFirstBootFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PilotKitId: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PilotKitId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDisconnectedPilotData: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseDisconnectedPilotData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInFirstBootFlow: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsInFirstBootFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeedAHelmet: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool NeedAHelmet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
