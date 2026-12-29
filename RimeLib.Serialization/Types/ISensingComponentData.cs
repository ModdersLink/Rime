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
	/// SensingComponentData, declared in Beyond, Contact, Glacier, Havana, MOHW, Morrison, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Havana, MOHW, Morrison, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISensingComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of SensingComponentData.Settings, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISensingSettings?: 'SensingSettings' from Contact, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SettingsUnion(ISensingSettings?, IDataContainer?);

		/// <summary>
		/// The type of SensingComponentData.Template, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISensingTemplateData?: 'SensingTemplateData' from Venice.<br/>
		/// </remarks>
		public union TemplateUnion(IDataContainer?, ISensingTemplateData?);

		/// <remarks>
		/// ScorerContainer: 'SensiblePriorizationContainer' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ISensiblePriorizationContainer? ScorerContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseContainer: 'SenseDataContainer' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ISenseDataContainer? SenseContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InformationStatesContainer: 'SensingInformationStateContainer' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ISensingInformationStateContainer? InformationStatesContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteringMaximumDistance: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float FilteringMaximumDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitOfSensiblePerEvaluation: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint LimitOfSensiblePerEvaluation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'SensingSettings' in Contact, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, MOHW, Venice.<br/>
		/// </remarks>
		SettingsUnion Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: true in Contact, Havana, Venice, Warsaw.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensibleDecayRate: 'FloatProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatProvider? SensibleDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x76d99a04: '_type_0xbd556c36[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xbd556c36> _field_0x76d99a04
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInformationStatesContainer: 'SensingInformationStateContainer' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISensingInformationStateContainer? SensingInformationStatesContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseSimulation: 'BoolProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBoolProvider? PauseSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4a009ae0: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x4a009ae0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdefb948f: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xdefb948f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponTransform: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool UseWeaponTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedPlayerMemory: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool SharedPlayerMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'DataContainer' in MOHW, 'SensingTemplateData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		TemplateUnion Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
